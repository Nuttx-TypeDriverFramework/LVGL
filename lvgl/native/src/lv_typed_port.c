#include <nuttx/config.h>

#include <lvgl/lv_typed_port.h>
#include <nuttx/typed/dma.h>
#include <nuttx/typed/platform.h>

#include <ctype.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdlib.h>
#include <string.h>

#ifdef CONFIG_OS_DISPLAY_MAX_DIRTY_RECTS
#  define LV_TYPED_MAX_DIRTY_RECTS ((uint32_t)CONFIG_OS_DISPLAY_MAX_DIRTY_RECTS)
#else
#  define LV_TYPED_MAX_DIRTY_RECTS 16u
#endif

#define LV_TYPED_DEFAULT_TIMEOUT_MS 500u
#define LV_TYPED_EXT_HEAP_NAME      "lvgl_ext_heap"

struct lv_typed_context
{
  os_display               disp;
  os_input                 touch;
  os_display_info          disp_info;
  os_pixel_format          pixel_fmt;
  uint32_t                 bpp;
  uint32_t                 present_timeout_ms;

  os_surface               fbs[2];
  uint8_t                 *fb_ptrs[2];
  bool                     fb_valid[2];
  bool                     fb_dirty_full[2];
  uint8_t                  draw_idx;
  bool                     draw_mapped;

  os_rect                  dirty_rects[LV_TYPED_MAX_DIRTY_RECTS];
  uint32_t                 dirty_count;
  bool                     dirty_overflow;

  lv_display_t            *lv_disp;
  lv_indev_t              *lv_touch;
  bool                     lv_inited;
  bool                     display_powered;
  bool                     ext_heap_owned;
  bool                     active_owned;

#ifdef CONFIG_OS_INPUT
  os_input_touch_snapshot  touch_snap;
  int32_t                  last_touch_x;
  int32_t                  last_touch_y;
#endif
  uint64_t                 frame_count;
};

static bool g_lv_typed_active = false;

static inline os_result lv_typed_res(os_status_code code)
{
  os_result r;

  r.code   = (uint16_t)code;
  r.domain = (uint8_t)OS_DOMAIN_DISPLAY;
  r.flags  = 0u;
  r.detail = 0u;
  return r;
}

static bool str_contains_ci(const char *haystack, const char *needle)
{
  size_t nlen;
  const char *p;

  if (haystack == NULL || needle == NULL || needle[0] == '\0')
    {
      return false;
    }

  nlen = strlen(needle);
  for (p = haystack; *p != '\0'; p++)
    {
      size_t k = 0u;

      while (k < nlen && p[k] != '\0' &&
             tolower((unsigned char)p[k]) == tolower((unsigned char)needle[k]))
        {
          k++;
        }

      if (k == nlen)
        {
          return true;
        }
    }

  return false;
}

static bool has_external_bulk_heap(void)
{
  uint32_t count = os_dma_heap_count();
  uint32_t i;

  for (i = 0u; i < count; i++)
    {
      os_dma_heap_info hinfo;

      memset(&hinfo, 0, sizeof(hinfo));
      if (os_dma_get_heap_info(i, &hinfo, NULL, 0u).code == OS_OK &&
          hinfo.preference == (uint8_t)OS_DMA_HEAP_EXTERNAL_BULK &&
          hinfo.total_bytes > 0u)
        {
          return true;
        }
    }

  return false;
}

static bool window_overlaps_existing_heap(const os_memory_window *win)
{
  uint32_t count = os_dma_heap_count();
  uint32_t i;
  uintptr_t w_start;
  uintptr_t w_last;

  if (win == NULL || win->size == 0u)
    {
      return true;
    }

  w_start = win->cpu_base;
  w_last  = w_start + (win->size - 1u);
  if (w_last < w_start)
    {
      return true;
    }

  for (i = 0u; i < count; i++)
    {
      os_dma_heap_info hinfo;
      os_result hres;
      uintptr_t h_start;
      uintptr_t h_last;

      memset(&hinfo, 0, sizeof(hinfo));
      hres = os_dma_get_heap_info(i, &hinfo, NULL, 0u);
      if (hres.code == OS_NOT_FOUND)
        {
          continue;
        }
      if (hres.code != OS_OK)
        {
          return true;
        }
      if (hinfo.cpu_base == 0u || hinfo.total_bytes == 0u)
        {
          continue;
        }

      h_start = hinfo.cpu_base;
      h_last  = h_start + (hinfo.total_bytes - 1u);
      if (h_last < h_start)
        {
          continue;
        }

      if (w_start <= h_last && h_start <= w_last)
        {
          return true;
        }
    }

  return false;
}

static const os_memory_window *find_external_rw_window(
  const char *explicit_name)
{
  const os_memory_topology *topo = os_dma_get_memory_topology();
  const os_memory_window *windows = NULL;
  const os_memory_window *best = NULL;
  uint32_t count = 0u;
  uint32_t i;

  if (topo != NULL && topo->windows != NULL && topo->window_count > 0u)
    {
      windows = topo->windows;
      count   = topo->window_count;
    }
  else
    {
      windows = os_platform_memory_windows(&count);
    }

  if (windows == NULL)
    {
      return NULL;
    }

  for (i = 0u; i < count; i++)
    {
      const os_memory_window *w = &windows[i];

      if (w->name == NULL || w->size == 0u || w->master_mask == 0u ||
          (w->access & OS_MEMORY_ACCESS_RW) != OS_MEMORY_ACCESS_RW)
        {
          continue;
        }

      if (window_overlaps_existing_heap(w))
        {
          continue;
        }

      if (explicit_name != NULL && explicit_name[0] != '\0')
        {
          if (strcmp(w->name, explicit_name) == 0)
            {
              return w;
            }
          continue;
        }

      if (!str_contains_ci(w->name, "sdram") &&
          !str_contains_ci(w->name, "psram"))
        {
          continue;
        }

      if (best == NULL || w->size > best->size)
        {
          best = w;
        }
    }

  return best;
}

static void ensure_external_dma_heap(lv_typed_context *ctx,
                                     const char *explicit_window_name)
{
  const os_memory_window *win;
  os_dma_heap_desc desc;

  if (has_external_bulk_heap())
    {
      return;
    }

  win = find_external_rw_window(explicit_window_name);
  if (win == NULL)
    {
      return;
    }

  memset(&desc, 0, sizeof(desc));
  desc.name         = LV_TYPED_EXT_HEAP_NAME;
  desc.cpu_base     = win->cpu_base;
  desc.dma_base     = win->dma_base;
  desc.size         = win->size;
  desc.master_mask  = win->master_mask;
  desc.preference   = (uint8_t)OS_DMA_HEAP_EXTERNAL_BULK;
  desc.use_krn_heap = false;

  if (os_dma_register_heap(&desc).code == OS_OK)
    {
      ctx->ext_heap_owned = true;
    }
}

static bool negotiate_pixel_format(uint32_t supported_mask,
                                   os_pixel_format *out_os_fmt,
                                   lv_color_format_t *out_lv_fmt)
{
  if ((supported_mask & OS_PIXEL_FMT_BIT(OS_PIXEL_FMT_RGB565)) != 0u)
    {
      *out_os_fmt = OS_PIXEL_FMT_RGB565;
#ifdef CONFIG_ENDIAN_BIG
      *out_lv_fmt = LV_COLOR_FORMAT_RGB565_SWAPPED;
#else
      *out_lv_fmt = LV_COLOR_FORMAT_RGB565;
#endif
      return true;
    }

  if ((supported_mask & OS_PIXEL_FMT_BIT(OS_PIXEL_FMT_XRGB8888)) != 0u)
    {
      *out_os_fmt = OS_PIXEL_FMT_XRGB8888;
      *out_lv_fmt = LV_COLOR_FORMAT_XRGB8888;
      return true;
    }

  if ((supported_mask & OS_PIXEL_FMT_BIT(OS_PIXEL_FMT_RGB888)) != 0u)
    {
      *out_os_fmt = OS_PIXEL_FMT_RGB888;
      *out_lv_fmt = LV_COLOR_FORMAT_RGB888;
      return true;
    }

  return false;
}

static uint32_t lv_typed_tick_cb(void)
{
  return (uint32_t)(os_typed_now_ns() / UINT64_C(1000000));
}

static bool clamp_area_to_rect(const lv_typed_context *ctx,
                               const lv_area_t *area,
                               os_rect *out_rect)
{
  int32_t x1;
  int32_t y1;
  int32_t x2;
  int32_t y2;
  int32_t max_x;
  int32_t max_y;

  if (area == NULL || ctx->disp_info.width == 0u || ctx->disp_info.height == 0u)
    {
      return false;
    }

  max_x = (int32_t)ctx->disp_info.width - 1;
  max_y = (int32_t)ctx->disp_info.height - 1;

  x1 = area->x1 < 0 ? 0 : area->x1;
  y1 = area->y1 < 0 ? 0 : area->y1;
  x2 = area->x2 > max_x ? max_x : area->x2;
  y2 = area->y2 > max_y ? max_y : area->y2;

  if (x1 > x2 || y1 > y2)
    {
      return false;
    }

  out_rect->x      = (uint16_t)x1;
  out_rect->y      = (uint16_t)y1;
  out_rect->width  = (uint16_t)(x2 - x1 + 1);
  out_rect->height = (uint16_t)(y2 - y1 + 1);
  return true;
}

static void record_dirty_rect(lv_typed_context *ctx, const os_rect *r)
{
  if (ctx->dirty_overflow)
    {
      return;
    }

  if (ctx->dirty_count < LV_TYPED_MAX_DIRTY_RECTS)
    {
      ctx->dirty_rects[ctx->dirty_count++] = *r;
    }
  else
    {
      ctx->dirty_overflow = true;
    }
}

static bool ensure_draw_fb_mapped(lv_typed_context *ctx)
{
  uint8_t *mapped_ptr = NULL;
  os_result mres;

  if (ctx->draw_mapped)
    {
      return true;
    }

  mres = os_surface_map_cpu(&ctx->fbs[ctx->draw_idx],
                            OS_SURFACE_MAP_READ_WRITE,
                            &mapped_ptr);
  if (mres.code == OS_OK && mapped_ptr == ctx->fb_ptrs[ctx->draw_idx])
    {
      ctx->draw_mapped = true;
      return true;
    }

  if (mres.code == OS_OK)
    {
      (void)os_surface_unmap_cpu(&ctx->fbs[ctx->draw_idx]);
    }

  ctx->fb_dirty_full[ctx->draw_idx] = true;
  return false;
}

/* Synchronize unchanged regions from the scanning front buffer into the active
 * draw buffer in DIRECT double-buffered mode while strictly obeying the
 * os_surface CPU map/unmap contract and recording synced rows for D-Cache clean.
 */
static void lv_typed_sync_cb(lv_display_t *disp, const lv_area_t *area)
{
  lv_typed_context *ctx = (lv_typed_context *)lv_display_get_user_data(disp);
  os_rect rect;

  if (ctx == NULL || !clamp_area_to_rect(ctx, area, &rect))
    {
      lv_display_sync_ready(disp);
      return;
    }

  if (!ensure_draw_fb_mapped(ctx))
    {
      lv_display_sync_ready(disp);
      return;
    }

  {
    uint8_t front_idx = (uint8_t)(ctx->draw_idx ^ 1u);
    const uint8_t *front_ptr = NULL;
    os_result res = os_surface_map_cpu_ro(&ctx->fbs[front_idx], &front_ptr);

    if (res.code == OS_OK && front_ptr != NULL)
      {
        uint32_t stride = ctx->fbs[ctx->draw_idx].stride_bytes;
        size_t row_bytes = (size_t)rect.width * (size_t)ctx->bpp;
        size_t x_off = (size_t)rect.x * (size_t)ctx->bpp;
        uint8_t *dst_base = ctx->fb_ptrs[ctx->draw_idx];
        uint32_t y;

        for (y = 0u; y < (uint32_t)rect.height; y++)
          {
            size_t row_off = ((size_t)(rect.y + y) * (size_t)stride) + x_off;

            memcpy(dst_base + row_off, front_ptr + row_off, row_bytes);
          }

        (void)os_surface_unmap_cpu(&ctx->fbs[front_idx]);
        record_dirty_rect(ctx, &rect);
      }
    else
      {
        if (res.code == OS_OK)
          {
            (void)os_surface_unmap_cpu(&ctx->fbs[front_idx]);
          }
        ctx->fb_dirty_full[ctx->draw_idx] = true;
      }
  }

  lv_display_sync_ready(disp);
}

static void lv_typed_render_start_cb(lv_event_t *e)
{
  lv_typed_context *ctx = (lv_typed_context *)lv_event_get_user_data(e);

  if (ctx != NULL)
    {
      (void)ensure_draw_fb_mapped(ctx);
    }
}

static void lv_typed_flush_cb(lv_display_t *disp,
                              const lv_area_t *area,
                              uint8_t *px_map)
{
  lv_typed_context *ctx = (lv_typed_context *)lv_display_get_user_data(disp);
  os_rect rect;

  if (ctx == NULL)
    {
      lv_display_flush_ready(disp);
      return;
    }

  if (px_map != ctx->fb_ptrs[ctx->draw_idx])
    {
      LV_LOG_ERROR("LVGL buffer phase mismatch (px_map=%p, expected=%p)",
                   (void *)px_map, (void *)ctx->fb_ptrs[ctx->draw_idx]);
      ctx->dirty_overflow = true;
    }

  if (clamp_area_to_rect(ctx, area, &rect))
    {
      record_dirty_rect(ctx, &rect);
    }

  if (!lv_display_flush_is_last(disp))
    {
      lv_display_flush_ready(disp);
      return;
    }

  {
    uint8_t cur_idx      = ctx->draw_idx;
    os_surface *cur      = &ctx->fbs[cur_idx];
    bool force_full      = ctx->dirty_overflow || ctx->fb_dirty_full[cur_idx];
    const os_rect *rects = force_full ? NULL : ctx->dirty_rects;
    uint32_t rect_count  = force_full ? 0u : ctx->dirty_count;
    uint8_t next_idx     = (uint8_t)(cur_idx ^ 1u);
    bool can_present     = true;

    if (ctx->draw_mapped)
      {
        (void)os_surface_unmap_cpu(cur);
        ctx->draw_mapped = false;
      }
    else
      {
        /* Recovery path when draw_fb was not mapped prior to rendering:
         * mark full-surface CPU dirty via WRITE_DISCARD (no invalidate)
         * and immediately unmap so os_display_present cleans D-Cache.
         */
        uint8_t *tmp_ptr = NULL;
        os_result rec_res = os_surface_map_cpu(cur,
                                               OS_SURFACE_MAP_WRITE_DISCARD,
                                               &tmp_ptr);

        if (rec_res.code == OS_OK)
          {
            (void)os_surface_unmap_cpu(cur);
            rects      = NULL;
            rect_count = 0u;
          }
        else
          {
            LV_LOG_ERROR("os_surface_map_cpu(cur, WRITE_DISCARD) failed (code=%u); skipping present",
                         (unsigned int)rec_res.code);
            can_present = false;
          }
      }

    ctx->dirty_count    = 0u;
    ctx->dirty_overflow = false;

    if (can_present)
      {
        os_result pres = os_display_present(ctx->disp,
                                            cur,
                                            rects,
                                            rect_count,
                                            OS_DISPLAY_PRESENT_SYNC,
                                            OS_DEADLINE_MS(ctx->present_timeout_ms));
        if (pres.code == OS_OK)
          {
            ctx->frame_count++;
            ctx->fb_dirty_full[cur_idx] = false;
          }
        else
          {
            LV_LOG_WARN("os_display_present failed (code=%u)",
                        (unsigned int)pres.code);
            ctx->fb_dirty_full[cur_idx] = true;
          }
      }
    else
      {
        ctx->fb_dirty_full[cur_idx] = true;
      }

    /* LVGL unconditionally swaps disp->buf_act on flushing_last after flush_cb
     * returns. Always advance draw_idx in lockstep so phase can never invert.
     */
    ctx->draw_idx = next_idx;
    if (!ensure_draw_fb_mapped(ctx))
      {
        LV_LOG_WARN("lv_typed: remap next fb failed");
      }
  }

  lv_display_flush_ready(disp);
}

#ifdef CONFIG_OS_INPUT
static void lv_typed_touch_read_cb(lv_indev_t *indev, lv_indev_data_t *data)
{
  lv_typed_context *ctx = (lv_typed_context *)lv_indev_get_user_data(indev);
  os_result res;

  if (ctx == NULL || ctx->touch.v == 0u)
    {
      data->state = LV_INDEV_STATE_RELEASED;
      return;
    }

  res = os_input_get_touch_state(ctx->touch, &ctx->touch_snap);
  if (res.code == OS_OK &&
      ctx->touch_snap.count > 0u &&
      ctx->touch_snap.points[0].active != 0u)
    {
      int32_t x = (int32_t)ctx->touch_snap.points[0].x;
      int32_t y = (int32_t)ctx->touch_snap.points[0].y;
      int32_t max_x = (int32_t)ctx->disp_info.width - 1;
      int32_t max_y = (int32_t)ctx->disp_info.height - 1;

      if (x < 0)
        {
          x = 0;
        }
      else if (x > max_x)
        {
          x = max_x;
        }

      if (y < 0)
        {
          y = 0;
        }
      else if (y > max_y)
        {
          y = max_y;
        }

      ctx->last_touch_x = x;
      ctx->last_touch_y = y;
      data->point.x     = x;
      data->point.y     = y;
      data->state       = LV_INDEV_STATE_PRESSED;
    }
  else
    {
      data->point.x = ctx->last_touch_x;
      data->point.y = ctx->last_touch_y;
      data->state   = LV_INDEV_STATE_RELEASED;
    }
}

static void init_touch_optional(lv_typed_context *ctx,
                                const lv_typed_config *cfg)
{
  os_input_info tinfo;
  os_result res;

  if (cfg->touch_alias == NULL && cfg->touch_path == NULL)
    {
      return;
    }

  if (cfg->touch_alias != NULL)
    {
      res = os_input_open(cfg->touch_alias, &ctx->touch);
    }
  else
    {
      res = os_input_open_path(cfg->touch_path, &ctx->touch);
    }

  if (res.code != OS_OK)
    {
      LV_LOG_WARN("Touch input open skipped/failed (code=%u); continuing without touch",
                  (unsigned int)res.code);
      ctx->touch = OS_INPUT_INVALID;
      return;
    }

  memset(&tinfo, 0, sizeof(tinfo));
  res = os_input_get_info(ctx->touch, &tinfo);
  if (res.code != OS_OK || (tinfo.caps & OS_INPUT_CAP_TOUCH) == 0u)
    {
      LV_LOG_WARN("Input device lacks OS_INPUT_CAP_TOUCH; continuing without touch");
      (void)os_input_close(ctx->touch, OS_DEADLINE_MS(ctx->present_timeout_ms));
      ctx->touch = OS_INPUT_INVALID;
      return;
    }

  ctx->lv_touch = lv_indev_create();
  if (ctx->lv_touch == NULL)
    {
      LV_LOG_WARN("lv_indev_create failed; continuing without touch");
      (void)os_input_close(ctx->touch, OS_DEADLINE_MS(ctx->present_timeout_ms));
      ctx->touch = OS_INPUT_INVALID;
      return;
    }

  lv_indev_set_type(ctx->lv_touch, LV_INDEV_TYPE_POINTER);
  lv_indev_set_display(ctx->lv_touch, ctx->lv_disp);
  lv_indev_set_user_data(ctx->lv_touch, ctx);
  lv_indev_set_read_cb(ctx->lv_touch, lv_typed_touch_read_cb);
}
#endif /* CONFIG_OS_INPUT */

os_result lv_typed_init(const lv_typed_config *cfg, lv_typed_context **out_ctx)
{
  lv_typed_context *ctx;
  lv_color_format_t lv_fmt;
  os_surface_spec spec;
  os_result res;
  uint32_t i;

  if (out_ctx != NULL)
    {
      *out_ctx = NULL;
    }

  if (cfg == NULL || out_ctx == NULL ||
      (cfg->display_alias == NULL && cfg->display_path == NULL))
    {
      return lv_typed_res(OS_INVALID_ARGUMENT);
    }

  if (__atomic_exchange_n(&g_lv_typed_active, true, __ATOMIC_ACQ_REL))
    {
      return lv_typed_res(OS_BUSY);
    }

  if (lv_is_initialized())
    {
      __atomic_store_n(&g_lv_typed_active, false, __ATOMIC_RELEASE);
      return lv_typed_res(OS_BUSY);
    }

  ctx = (lv_typed_context *)calloc(1u, sizeof(*ctx));
  if (ctx == NULL)
    {
      __atomic_store_n(&g_lv_typed_active, false, __ATOMIC_RELEASE);
      return lv_typed_res(OS_NO_MEMORY);
    }

  ctx->active_owned       = true;
  ctx->disp               = OS_DISPLAY_INVALID;
  ctx->touch              = OS_INPUT_INVALID;
  ctx->present_timeout_ms = cfg->present_timeout_ms != 0u
                              ? cfg->present_timeout_ms
                              : LV_TYPED_DEFAULT_TIMEOUT_MS;

  if (cfg->enable_auto_external_dma_heap)
    {
      ensure_external_dma_heap(ctx, cfg->external_heap_window_name);
    }

  if (cfg->display_alias != NULL)
    {
      res = os_display_open(cfg->display_alias, &ctx->disp);
    }
  else
    {
      res = os_display_open_path(cfg->display_path, &ctx->disp);
    }

  if (res.code != OS_OK)
    {
      goto fail;
    }

  res = os_display_get_info(ctx->disp, &ctx->disp_info);
  if (res.code != OS_OK)
    {
      goto fail;
    }

  if (ctx->disp_info.width == 0u || ctx->disp_info.height == 0u)
    {
      res = lv_typed_res(OS_INVALID_ARGUMENT);
      goto fail;
    }

  if (!negotiate_pixel_format(ctx->disp_info.supported_formats,
                              &ctx->pixel_fmt,
                              &lv_fmt))
    {
      res = lv_typed_res(OS_UNSUPPORTED);
      goto fail;
    }

  ctx->bpp = os_pixel_format_bpp(ctx->pixel_fmt);
  if (ctx->bpp == 0u)
    {
      res = lv_typed_res(OS_UNSUPPORTED);
      goto fail;
    }

  memset(&spec, 0, sizeof(spec));
  spec.width  = ctx->disp_info.width;
  spec.height = ctx->disp_info.height;
  spec.format = ctx->pixel_fmt;

  for (i = 0u; i < 2u; i++)
    {
      res = os_display_fb_alloc(ctx->disp, &spec, &ctx->fbs[i]);
      if (res.code != OS_OK)
        {
          goto fail;
        }
      ctx->fb_valid[i] = true;

      /* os_display_fb_alloc() already zero-initializes via os_dma_alloc();
       * briefly map/unmap to obtain and validate the CPU base pointer without
       * performing a redundant full-buffer memset.
       */
      res = os_surface_map_cpu(&ctx->fbs[i],
                               OS_SURFACE_MAP_READ_WRITE,
                               &ctx->fb_ptrs[i]);
      if (res.code != OS_OK || ctx->fb_ptrs[i] == NULL)
        {
          if (res.code == OS_OK)
            {
              (void)os_surface_unmap_cpu(&ctx->fbs[i]);
              res = lv_typed_res(OS_IO_ERROR);
            }
          goto fail;
        }

      res = os_surface_unmap_cpu(&ctx->fbs[i]);
      if (res.code != OS_OK)
        {
          goto fail;
        }
    }

  if (ctx->fb_ptrs[0] == ctx->fb_ptrs[1] ||
      ctx->fbs[0].stride_bytes != ctx->fbs[1].stride_bytes ||
      ctx->fbs[0].size_bytes != ctx->fbs[1].size_bytes)
    {
      res = lv_typed_res(OS_CONFIG_CONFLICT);
      goto fail;
    }

  /* Present cleared fb[1] as the initial front buffer, stage target brightness,
   * and power on the display so the backlight ramps directly to target level.
   */
  res = os_display_present(ctx->disp,
                           &ctx->fbs[1],
                           NULL,
                           0u,
                           OS_DISPLAY_PRESENT_SYNC,
                           OS_DEADLINE_MS(ctx->present_timeout_ms));
  if (res.code != OS_OK)
    {
      goto fail;
    }

  if ((ctx->disp_info.caps & OS_DISPLAY_CAP_BACKLIGHT) != 0u)
    {
      uint32_t ppm = cfg->brightness_ppm > OS_DISPLAY_BRIGHTNESS_MAX_PPM
                       ? OS_DISPLAY_BRIGHTNESS_MAX_PPM
                       : cfg->brightness_ppm;

      (void)os_display_set_brightness(ctx->disp, ppm);
    }

  res = os_display_set_power(ctx->disp,
                             OS_DISPLAY_POWER_ON,
                             OS_DEADLINE_MS(ctx->present_timeout_ms));
  if (res.code != OS_OK)
    {
      goto fail;
    }
  ctx->display_powered = true;

  /* Map fb[0] as the initial LVGL draw buffer (matches LVGL buf_act == buf_1). */
  {
    uint8_t *draw_ptr = NULL;

    res = os_surface_map_cpu(&ctx->fbs[0], OS_SURFACE_MAP_READ_WRITE, &draw_ptr);
    if (res.code != OS_OK || draw_ptr != ctx->fb_ptrs[0])
      {
        if (res.code == OS_OK)
          {
            (void)os_surface_unmap_cpu(&ctx->fbs[0]);
            res = lv_typed_res(OS_IO_ERROR);
          }
        goto fail;
      }

    ctx->draw_idx    = 0u;
    ctx->draw_mapped = true;
  }

  lv_init();
  ctx->lv_inited = true;
  lv_tick_set_cb(lv_typed_tick_cb);

  ctx->lv_disp = lv_display_create((int32_t)ctx->disp_info.width,
                                   (int32_t)ctx->disp_info.height);
  if (ctx->lv_disp == NULL)
    {
      res = lv_typed_res(OS_NO_MEMORY);
      goto fail;
    }

  lv_display_set_color_format(ctx->lv_disp, lv_fmt);
  lv_display_set_buffers_with_stride(ctx->lv_disp,
                                     ctx->fb_ptrs[0],
                                     ctx->fb_ptrs[1],
                                     ctx->fbs[0].size_bytes,
                                     ctx->fbs[0].stride_bytes,
                                     LV_DISPLAY_RENDER_MODE_DIRECT);
  if (lv_display_get_buf_active(ctx->lv_disp) == NULL)
    {
      res = lv_typed_res(OS_CONFIG_CONFLICT);
      goto fail;
    }

  lv_display_set_user_data(ctx->lv_disp, ctx);
  lv_display_add_event_cb(ctx->lv_disp,
                          lv_typed_render_start_cb,
                          LV_EVENT_RENDER_START,
                          ctx);
  lv_display_set_sync_cb(ctx->lv_disp, lv_typed_sync_cb);
  lv_display_set_flush_cb(ctx->lv_disp, lv_typed_flush_cb);

#ifdef CONFIG_OS_INPUT
  init_touch_optional(ctx, cfg);
#endif

  *out_ctx = ctx;
  return OS_RESULT_OK;

fail:
  lv_typed_deinit(ctx);
  return res;
}

void lv_typed_deinit(lv_typed_context *ctx)
{
  os_deadline dl;

  if (ctx == NULL)
    {
      return;
    }

  dl = OS_DEADLINE_MS(ctx->present_timeout_ms != 0u
                        ? ctx->present_timeout_ms
                        : LV_TYPED_DEFAULT_TIMEOUT_MS);

  if (ctx->lv_touch != NULL)
    {
      lv_indev_delete(ctx->lv_touch);
      ctx->lv_touch = NULL;
    }

  if (ctx->lv_disp != NULL)
    {
      lv_display_delete(ctx->lv_disp);
      ctx->lv_disp = NULL;
    }

  if (ctx->lv_inited)
    {
      lv_deinit();
      ctx->lv_inited = false;
    }

  if (ctx->draw_mapped && ctx->fb_valid[ctx->draw_idx])
    {
      (void)os_surface_unmap_cpu(&ctx->fbs[ctx->draw_idx]);
      ctx->draw_mapped = false;
    }

  if (ctx->disp.v != 0u)
    {
      if (ctx->display_powered &&
          (ctx->disp_info.caps & OS_DISPLAY_CAP_BACKLIGHT) != 0u)
        {
          (void)os_display_set_brightness(ctx->disp, 0u);
        }

      /* Always transition display to POWER_OFF before freeing framebuffers so
       * any preloaded/queued front slot is drained even on init rollback.
       */
      (void)os_display_set_power(ctx->disp, OS_DISPLAY_POWER_OFF, dl);
      ctx->display_powered = false;

      if (ctx->fb_valid[1])
        {
          (void)os_display_fb_free(ctx->disp, &ctx->fbs[1]);
          ctx->fb_valid[1] = false;
        }

      if (ctx->fb_valid[0])
        {
          (void)os_display_fb_free(ctx->disp, &ctx->fbs[0]);
          ctx->fb_valid[0] = false;
        }

      (void)os_display_close(ctx->disp, dl);
      ctx->disp = OS_DISPLAY_INVALID;
    }

#ifdef CONFIG_OS_INPUT
  if (ctx->touch.v != 0u)
    {
      (void)os_input_close(ctx->touch, dl);
      ctx->touch = OS_INPUT_INVALID;
    }
#endif

  if (ctx->ext_heap_owned)
    {
      (void)os_dma_unregister_heap(LV_TYPED_EXT_HEAP_NAME);
      ctx->ext_heap_owned = false;
    }

  if (ctx->active_owned)
    {
      ctx->active_owned = false;
      __atomic_store_n(&g_lv_typed_active, false, __ATOMIC_RELEASE);
    }

  free(ctx);
}

lv_display_t *lv_typed_get_display(const lv_typed_context *ctx)
{
  return ctx != NULL ? ctx->lv_disp : NULL;
}

lv_indev_t *lv_typed_get_touch_indev(const lv_typed_context *ctx)
{
  return ctx != NULL ? ctx->lv_touch : NULL;
}

os_display lv_typed_get_os_display(const lv_typed_context *ctx)
{
  return ctx != NULL ? ctx->disp : OS_DISPLAY_INVALID;
}

os_input lv_typed_get_os_input(const lv_typed_context *ctx)
{
  return ctx != NULL ? ctx->touch : OS_INPUT_INVALID;
}

os_pixel_format lv_typed_get_pixel_format(const lv_typed_context *ctx)
{
  return ctx != NULL ? ctx->pixel_fmt : (os_pixel_format)0u;
}

uint16_t lv_typed_get_width(const lv_typed_context *ctx)
{
  return ctx != NULL ? ctx->disp_info.width : 0u;
}

uint16_t lv_typed_get_height(const lv_typed_context *ctx)
{
  return ctx != NULL ? ctx->disp_info.height : 0u;
}

uint64_t lv_typed_get_frame_count(const lv_typed_context *ctx)
{
  return ctx != NULL ? ctx->frame_count : 0u;
}

bool lv_typed_has_touch(const lv_typed_context *ctx)
{
  return ctx != NULL && ctx->lv_touch != NULL;
}
