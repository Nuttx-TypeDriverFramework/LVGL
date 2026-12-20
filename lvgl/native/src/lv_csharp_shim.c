#include <nuttx/config.h>

#include <lvgl/lv_csharp_shim.h>
#include <lvgl/lv_typed_port.h>

#include <stddef.h>
#include <stdint.h>
#include <string.h>

/*============================================================================
 * Compile-Time ABI Iron Cage (matches C# NuttX.Lvgl unmanaged structs/enums)
 *============================================================================*/

_Static_assert(sizeof(lv_area_t) == 16u, "lv_area_t size mismatch");
_Static_assert(offsetof(lv_area_t, x1) == 0u, "lv_area_t.x1 offset mismatch");
_Static_assert(offsetof(lv_area_t, y1) == 4u, "lv_area_t.y1 offset mismatch");
_Static_assert(offsetof(lv_area_t, x2) == 8u, "lv_area_t.x2 offset mismatch");
_Static_assert(offsetof(lv_area_t, y2) == 12u, "lv_area_t.y2 offset mismatch");

_Static_assert(sizeof(lv_point_t) == 8u, "lv_point_t size mismatch");
_Static_assert(offsetof(lv_point_t, x) == 0u, "lv_point_t.x offset mismatch");
_Static_assert(offsetof(lv_point_t, y) == 4u, "lv_point_t.y offset mismatch");

_Static_assert(sizeof(lv_color_t) == 3u, "lv_color_t size mismatch");
_Static_assert(offsetof(lv_color_t, blue) == 0u, "lv_color_t.blue offset mismatch");
_Static_assert(offsetof(lv_color_t, green) == 1u, "lv_color_t.green offset mismatch");
_Static_assert(offsetof(lv_color_t, red) == 2u, "lv_color_t.red offset mismatch");

_Static_assert(sizeof(lv_color32_t) == 4u, "lv_color32_t size mismatch");
_Static_assert(offsetof(lv_color32_t, blue) == 0u, "lv_color32_t.blue offset mismatch");
_Static_assert(offsetof(lv_color32_t, green) == 1u, "lv_color32_t.green offset mismatch");
_Static_assert(offsetof(lv_color32_t, red) == 2u, "lv_color32_t.red offset mismatch");
_Static_assert(offsetof(lv_color32_t, alpha) == 3u, "lv_color32_t.alpha offset mismatch");

_Static_assert(LV_SIZE_CONTENT == 0x3FFFFFFF, "LV_SIZE_CONTENT mismatch");
_Static_assert(LV_PCT(100) == (0x20000000 | 100), "LV_PCT(100) mismatch");

_Static_assert(LV_ALIGN_DEFAULT == 0, "LV_ALIGN_DEFAULT mismatch");
_Static_assert(LV_ALIGN_TOP_LEFT == 1, "LV_ALIGN_TOP_LEFT mismatch");
_Static_assert(LV_ALIGN_CENTER == 9, "LV_ALIGN_CENTER mismatch");
_Static_assert(LV_ALIGN_OUT_RIGHT_BOTTOM == 21, "LV_ALIGN_OUT_RIGHT_BOTTOM mismatch");

_Static_assert(LV_EVENT_ALL == 0, "LV_EVENT_ALL mismatch");
_Static_assert(LV_EVENT_PRESSED == 1, "LV_EVENT_PRESSED mismatch");
_Static_assert(LV_EVENT_CLICKED == 10, "LV_EVENT_CLICKED mismatch");
_Static_assert(LV_EVENT_RELEASED == 11, "LV_EVENT_RELEASED mismatch");
_Static_assert(LV_EVENT_VALUE_CHANGED == 39, "LV_EVENT_VALUE_CHANGED mismatch");
_Static_assert(LV_EVENT_READY == 42, "LV_EVENT_READY mismatch");
_Static_assert(LV_EVENT_CANCEL == 43, "LV_EVENT_CANCEL mismatch");
_Static_assert(LV_EVENT_DELETE == 48, "LV_EVENT_DELETE mismatch");
_Static_assert(LV_EVENT_PREPROCESS == 0x8000, "LV_EVENT_PREPROCESS mismatch");

_Static_assert(LV_PART_MAIN == 0x000000, "LV_PART_MAIN mismatch");
_Static_assert(LV_PART_SCROLLBAR == 0x010000, "LV_PART_SCROLLBAR mismatch");
_Static_assert(LV_PART_INDICATOR == 0x020000, "LV_PART_INDICATOR mismatch");
_Static_assert(LV_PART_KNOB == 0x030000, "LV_PART_KNOB mismatch");
_Static_assert(LV_PART_SELECTED == 0x040000, "LV_PART_SELECTED mismatch");
_Static_assert(LV_PART_ITEMS == 0x050000, "LV_PART_ITEMS mismatch");
_Static_assert(LV_PART_CURSOR == 0x060000, "LV_PART_CURSOR mismatch");
_Static_assert(LV_PART_ANY == 0x0F0000, "LV_PART_ANY mismatch");

_Static_assert(LV_STATE_DEFAULT == 0, "LV_STATE_DEFAULT mismatch");
_Static_assert(LV_STATE_CHECKED == (1u << 2), "LV_STATE_CHECKED mismatch");
_Static_assert(LV_STATE_FOCUSED == (1u << 3), "LV_STATE_FOCUSED mismatch");
_Static_assert(LV_STATE_PRESSED == (1u << 7), "LV_STATE_PRESSED mismatch");
_Static_assert(LV_STATE_DISABLED == (1u << 9), "LV_STATE_DISABLED mismatch");
_Static_assert(LV_STATE_ANY == 0xFFFF, "LV_STATE_ANY mismatch");

#if LV_USE_FLEX
_Static_assert(LV_FLEX_FLOW_ROW == 0x00, "LV_FLEX_FLOW_ROW mismatch");
_Static_assert(LV_FLEX_FLOW_COLUMN == 0x01, "LV_FLEX_FLOW_COLUMN mismatch");
_Static_assert(LV_FLEX_FLOW_ROW_WRAP == 0x04, "LV_FLEX_FLOW_ROW_WRAP mismatch");
_Static_assert(LV_FLEX_FLOW_COLUMN_WRAP == 0x05, "LV_FLEX_FLOW_COLUMN_WRAP mismatch");
_Static_assert(LV_FLEX_ALIGN_START == 0, "LV_FLEX_ALIGN_START mismatch");
_Static_assert(LV_FLEX_ALIGN_END == 1, "LV_FLEX_ALIGN_END mismatch");
_Static_assert(LV_FLEX_ALIGN_CENTER == 2, "LV_FLEX_ALIGN_CENTER mismatch");
_Static_assert(LV_FLEX_ALIGN_SPACE_EVENLY == 3, "LV_FLEX_ALIGN_SPACE_EVENLY mismatch");
_Static_assert(LV_FLEX_ALIGN_SPACE_AROUND == 4, "LV_FLEX_ALIGN_SPACE_AROUND mismatch");
_Static_assert(LV_FLEX_ALIGN_SPACE_BETWEEN == 5, "LV_FLEX_ALIGN_SPACE_BETWEEN mismatch");
#endif

_Static_assert(LV_OBJ_FLAG_HIDDEN == (1u << 0), "LV_OBJ_FLAG_HIDDEN mismatch");
_Static_assert(LV_OBJ_FLAG_CLICKABLE == (1u << 1), "LV_OBJ_FLAG_CLICKABLE mismatch");
_Static_assert(LV_OBJ_FLAG_CHECKABLE == (1u << 3), "LV_OBJ_FLAG_CHECKABLE mismatch");
_Static_assert(LV_OBJ_FLAG_SCROLLABLE == (1u << 4), "LV_OBJ_FLAG_SCROLLABLE mismatch");

_Static_assert(LV_OPA_TRANSP == 0, "LV_OPA_TRANSP mismatch");
_Static_assert(LV_OPA_50 == 127, "LV_OPA_50 mismatch");
_Static_assert(LV_OPA_COVER == 255, "LV_OPA_COVER mismatch");

#if LV_USE_ROLLER
_Static_assert(LV_ROLLER_MODE_NORMAL == 0, "LV_ROLLER_MODE_NORMAL mismatch");
_Static_assert(LV_ROLLER_MODE_INFINITE == 1, "LV_ROLLER_MODE_INFINITE mismatch");
#endif

/*============================================================================
 * Port & Event Loop
 *============================================================================*/

static lv_typed_context *g_cs_port_ctx = NULL;

int32_t lv_cs_port_init(const char *display_path,
                        const char *input_path)
{
  lv_typed_config cfg;
  os_result res;

  if (g_cs_port_ctx != NULL)
    {
      return -(int32_t)OS_BUSY;
    }

  memset(&cfg, 0, sizeof(cfg));
  cfg.display_path = (display_path != NULL && display_path[0] != '\0')
                       ? display_path
                       : "/dev/display0";
  cfg.touch_path   = (input_path != NULL && input_path[0] != '\0')
                       ? input_path
                       : NULL;
  cfg.brightness_ppm = OS_DISPLAY_BRIGHTNESS_MAX_PPM;
  cfg.enable_auto_external_dma_heap = true;

  res = lv_typed_init(&cfg, &g_cs_port_ctx);
  if (res.code != OS_OK)
    {
      g_cs_port_ctx = NULL;
      return -(int32_t)res.code;
    }

  return 0;
}

void lv_cs_port_deinit(void)
{
  if (g_cs_port_ctx != NULL)
    {
      lv_typed_deinit(g_cs_port_ctx);
      g_cs_port_ctx = NULL;
    }
}

uint32_t lv_cs_port_timer_handler(void)
{
  return lv_timer_handler();
}

void lv_cs_port_tick_inc(uint32_t ms)
{
  lv_tick_inc(ms);
}

lv_obj_t *lv_cs_screen_active(void)
{
  return lv_screen_active();
}

void lv_cs_screen_load(lv_obj_t *scr)
{
  if (scr != NULL)
    {
      lv_screen_load(scr);
    }
}

/*============================================================================
 * Styles
 *============================================================================*/

lv_style_t *lv_cs_style_create(void)
{
  lv_style_t *style = (lv_style_t *)lv_malloc_zeroed(sizeof(lv_style_t));

  if (style != NULL)
    {
      lv_style_init(style);
    }

  return style;
}

void lv_cs_style_delete(lv_style_t *style)
{
  if (style != NULL)
    {
      lv_style_reset(style);
      lv_free(style);
    }
}

void lv_cs_style_set_bg_color_hex(lv_style_t *style, uint32_t hex)
{
  if (style != NULL)
    {
      lv_style_set_bg_color(style, lv_color_hex(hex));
    }
}

void lv_cs_style_set_text_color_hex(lv_style_t *style, uint32_t hex)
{
  if (style != NULL)
    {
      lv_style_set_text_color(style, lv_color_hex(hex));
    }
}

void lv_cs_style_set_border_color_hex(lv_style_t *style, uint32_t hex)
{
  if (style != NULL)
    {
      lv_style_set_border_color(style, lv_color_hex(hex));
    }
}

void lv_cs_style_set_bg_opa(lv_style_t *style, uint8_t opa)
{
  if (style != NULL)
    {
      lv_style_set_bg_opa(style, (lv_opa_t)opa);
    }
}

void lv_cs_style_set_radius(lv_style_t *style, int32_t radius)
{
  if (style != NULL)
    {
      lv_style_set_radius(style, radius);
    }
}

void lv_cs_style_set_border_width(lv_style_t *style, int32_t width)
{
  if (style != NULL)
    {
      lv_style_set_border_width(style, width);
    }
}

void lv_cs_style_set_pad_all(lv_style_t *style, int32_t pad)
{
  if (style != NULL)
    {
      lv_style_set_pad_all(style, pad);
    }
}

void lv_cs_style_set_pad_row(lv_style_t *style, int32_t pad)
{
  if (style != NULL)
    {
      lv_style_set_pad_row(style, pad);
    }
}

void lv_cs_style_set_pad_column(lv_style_t *style, int32_t pad)
{
  if (style != NULL)
    {
      lv_style_set_pad_column(style, pad);
    }
}

void lv_cs_obj_add_style(lv_obj_t         *obj,
                         const lv_style_t *style,
                         uint32_t          selector)
{
  if (obj != NULL && style != NULL)
    {
      lv_obj_add_style(obj, style, (lv_style_selector_t)selector);
    }
}

/*============================================================================
 * Object Inline Style Shortcuts
 *============================================================================*/

void lv_cs_obj_set_style_bg_color_hex(lv_obj_t *obj,
                                      uint32_t  hex,
                                      uint32_t  selector)
{
  if (obj != NULL)
    {
      lv_obj_set_style_bg_color(obj,
                                lv_color_hex(hex),
                                (lv_style_selector_t)selector);
    }
}

void lv_cs_obj_set_style_text_color_hex(lv_obj_t *obj,
                                        uint32_t  hex,
                                        uint32_t  selector)
{
  if (obj != NULL)
    {
      lv_obj_set_style_text_color(obj,
                                  lv_color_hex(hex),
                                  (lv_style_selector_t)selector);
    }
}

void lv_cs_obj_set_style_bg_opa(lv_obj_t *obj,
                                uint8_t   opa,
                                uint32_t  selector)
{
  if (obj != NULL)
    {
      lv_obj_set_style_bg_opa(obj,
                              (lv_opa_t)opa,
                              (lv_style_selector_t)selector);
    }
}

void lv_cs_obj_set_style_radius(lv_obj_t *obj,
                                int32_t   radius,
                                uint32_t  selector)
{
  if (obj != NULL)
    {
      lv_obj_set_style_radius(obj, radius, (lv_style_selector_t)selector);
    }
}

void lv_cs_obj_set_style_pad_all(lv_obj_t *obj,
                                 int32_t   pad,
                                 uint32_t  selector)
{
  if (obj != NULL)
    {
      lv_obj_set_style_pad_all(obj, pad, (lv_style_selector_t)selector);
    }
}

void lv_cs_obj_set_style_pad_row(lv_obj_t *obj,
                                 int32_t   pad,
                                 uint32_t  selector)
{
  if (obj != NULL)
    {
      lv_obj_set_style_pad_row(obj, pad, (lv_style_selector_t)selector);
    }
}

void lv_cs_obj_set_style_pad_column(lv_obj_t *obj,
                                    int32_t   pad,
                                    uint32_t  selector)
{
  if (obj != NULL)
    {
      lv_obj_set_style_pad_column(obj, pad, (lv_style_selector_t)selector);
    }
}

void lv_cs_obj_set_style_border_width(lv_obj_t *obj,
                                      int32_t   width,
                                      uint32_t  selector)
{
  if (obj != NULL)
    {
      lv_obj_set_style_border_width(obj, width, (lv_style_selector_t)selector);
    }
}

void lv_cs_obj_set_style_border_color_hex(lv_obj_t *obj,
                                          uint32_t  hex,
                                          uint32_t  selector)
{
  if (obj != NULL)
    {
      lv_obj_set_style_border_color(obj,
                                    lv_color_hex(hex),
                                    (lv_style_selector_t)selector);
    }
}

static const lv_font_t *lv_cs_resolve_font(uint32_t font_size)
{
  switch (font_size)
    {
#if LV_FONT_MONTSERRAT_14
      case 14u:
        return &lv_font_montserrat_14;
#endif
#if LV_FONT_MONTSERRAT_16
      case 16u:
        return &lv_font_montserrat_16;
#endif
#if LV_FONT_MONTSERRAT_20
      case 20u:
        return &lv_font_montserrat_20;
#endif
#if LV_FONT_MONTSERRAT_24
      case 24u:
        return &lv_font_montserrat_24;
#endif
      default:
        return LV_FONT_DEFAULT;
    }
}

void lv_cs_obj_set_style_text_font_size(lv_obj_t *obj,
                                        uint32_t  font_size,
                                        uint32_t  selector)
{
  if (obj != NULL)
    {
      lv_obj_set_style_text_font(obj,
                                 lv_cs_resolve_font(font_size),
                                 (lv_style_selector_t)selector);
    }
}

/*============================================================================
 * Base Object Operations
 *============================================================================*/

lv_obj_t *lv_cs_obj_create(lv_obj_t *parent)
{
  return lv_obj_create(parent);
}

void lv_cs_obj_delete(lv_obj_t *obj)
{
  if (obj != NULL)
    {
      lv_obj_delete(obj);
    }
}

void lv_cs_obj_clean(lv_obj_t *obj)
{
  if (obj != NULL)
    {
      lv_obj_clean(obj);
    }
}

void lv_cs_obj_set_pos(lv_obj_t *obj, int32_t x, int32_t y)
{
  if (obj != NULL)
    {
      lv_obj_set_pos(obj, x, y);
    }
}

void lv_cs_obj_set_x(lv_obj_t *obj, int32_t x)
{
  if (obj != NULL)
    {
      lv_obj_set_x(obj, x);
    }
}

void lv_cs_obj_set_y(lv_obj_t *obj, int32_t y)
{
  if (obj != NULL)
    {
      lv_obj_set_y(obj, y);
    }
}

void lv_cs_obj_set_size(lv_obj_t *obj, int32_t w, int32_t h)
{
  if (obj != NULL)
    {
      lv_obj_set_size(obj, w, h);
    }
}

void lv_cs_obj_set_width(lv_obj_t *obj, int32_t w)
{
  if (obj != NULL)
    {
      lv_obj_set_width(obj, w);
    }
}

void lv_cs_obj_set_height(lv_obj_t *obj, int32_t h)
{
  if (obj != NULL)
    {
      lv_obj_set_height(obj, h);
    }
}

void lv_cs_obj_align(lv_obj_t *obj,
                     uint32_t  align,
                     int32_t   x_ofs,
                     int32_t   y_ofs)
{
  if (obj != NULL)
    {
      lv_obj_align(obj, (lv_align_t)align, x_ofs, y_ofs);
    }
}

void lv_cs_obj_center(lv_obj_t *obj)
{
  if (obj != NULL)
    {
      lv_obj_center(obj);
    }
}

typedef struct lv_cs_flag_entry
{
  uint32_t bit;
  void (*set_fn)(lv_obj_t *obj, bool en);
  bool (*get_fn)(const lv_obj_t *obj);
} lv_cs_flag_entry;

static const lv_cs_flag_entry g_cs_flag_table[] =
{
  { LV_OBJ_FLAG_HIDDEN,                lv_obj_set_hidden,                lv_obj_is_hidden },
  { LV_OBJ_FLAG_CLICKABLE,             lv_obj_set_clickable,             lv_obj_is_clickable },
  { LV_OBJ_FLAG_CLICK_FOCUSABLE,       lv_obj_set_click_focusable,       lv_obj_is_click_focusable },
  { LV_OBJ_FLAG_CHECKABLE,             lv_obj_set_checkable,             lv_obj_is_checkable },
  { LV_OBJ_FLAG_SCROLLABLE,            lv_obj_set_scrollable,            lv_obj_is_scrollable },
  { LV_OBJ_FLAG_SCROLL_ELASTIC,        lv_obj_set_scroll_elastic,        lv_obj_is_scroll_elastic },
  { LV_OBJ_FLAG_SCROLL_MOMENTUM,       lv_obj_set_scroll_momentum,       lv_obj_is_scroll_momentum },
  { LV_OBJ_FLAG_SCROLL_ONE,            lv_obj_set_scroll_one,            lv_obj_is_scroll_one },
  { LV_OBJ_FLAG_SCROLL_CHAIN_HOR,      lv_obj_set_scroll_chain_hor,      lv_obj_is_scroll_chain_hor },
  { LV_OBJ_FLAG_SCROLL_CHAIN_VER,      lv_obj_set_scroll_chain_ver,      lv_obj_is_scroll_chain_ver },
  { LV_OBJ_FLAG_SCROLL_ON_FOCUS,       lv_obj_set_scroll_on_focus,       lv_obj_is_scroll_on_focus },
  { LV_OBJ_FLAG_SCROLL_WITH_ARROW,     lv_obj_set_scroll_with_arrow,     lv_obj_is_scroll_with_arrow },
  { LV_OBJ_FLAG_SNAPPABLE,             lv_obj_set_snappable,             lv_obj_is_snappable },
  { LV_OBJ_FLAG_PRESS_LOCK,            lv_obj_set_press_lock,            lv_obj_is_press_lock },
  { LV_OBJ_FLAG_EVENT_BUBBLE,          lv_obj_set_event_bubble,          lv_obj_is_event_bubble },
  { LV_OBJ_FLAG_GESTURE_BUBBLE,        lv_obj_set_gesture_bubble,        lv_obj_is_gesture_bubble },
  { LV_OBJ_FLAG_ADV_HITTEST,           lv_obj_set_adv_hittest,           lv_obj_is_adv_hittest },
  { LV_OBJ_FLAG_IGNORE_LAYOUT,         lv_obj_set_ignore_layout,         lv_obj_is_ignore_layout },
  { LV_OBJ_FLAG_FLOATING,              lv_obj_set_floating,              lv_obj_is_floating },
  { LV_OBJ_FLAG_SEND_DRAW_TASK_EVENTS, lv_obj_set_send_draw_task_events, lv_obj_is_send_draw_task_events },
  { LV_OBJ_FLAG_OVERFLOW_VISIBLE,      lv_obj_set_overflow_visible,      lv_obj_is_overflow_visible },
  { LV_OBJ_FLAG_EVENT_TRICKLE,         lv_obj_set_event_trickle,         lv_obj_is_event_trickle },
  { LV_OBJ_FLAG_STATE_TRICKLE,         lv_obj_set_state_trickle,         lv_obj_is_state_trickle },
#if LV_USE_FLEX
  { LV_OBJ_FLAG_FLEX_IN_NEW_TRACK,     lv_obj_set_flex_in_new_track,     lv_obj_is_flex_in_new_track },
#endif
};

static void lv_cs_obj_apply_flags(lv_obj_t *obj, uint32_t flag, bool en)
{
  size_t i;

  if (obj == NULL || flag == 0u)
    {
      return;
    }

  for (i = 0u; i < (sizeof(g_cs_flag_table) / sizeof(g_cs_flag_table[0])); i++)
    {
      if ((flag & g_cs_flag_table[i].bit) != 0u)
        {
          g_cs_flag_table[i].set_fn(obj, en);
        }
    }
}

void lv_cs_obj_add_flag(lv_obj_t *obj, uint32_t flag)
{
  lv_cs_obj_apply_flags(obj, flag, true);
}

void lv_cs_obj_remove_flag(lv_obj_t *obj, uint32_t flag)
{
  lv_cs_obj_apply_flags(obj, flag, false);
}

bool lv_cs_obj_has_flag(const lv_obj_t *obj, uint32_t flag)
{
  size_t i;
  uint32_t matched = 0u;

  if (obj == NULL || flag == 0u)
    {
      return false;
    }

  for (i = 0u; i < (sizeof(g_cs_flag_table) / sizeof(g_cs_flag_table[0])); i++)
    {
      if ((flag & g_cs_flag_table[i].bit) != 0u)
        {
          if (!g_cs_flag_table[i].get_fn(obj))
            {
              return false;
            }
          matched |= g_cs_flag_table[i].bit;
        }
    }

  return matched == flag;
}

void lv_cs_obj_add_state(lv_obj_t *obj, uint32_t state)
{
  if (obj != NULL)
    {
      lv_obj_add_state(obj, (lv_state_t)state);
    }
}

void lv_cs_obj_remove_state(lv_obj_t *obj, uint32_t state)
{
  if (obj != NULL)
    {
      lv_obj_remove_state(obj, (lv_state_t)state);
    }
}

bool lv_cs_obj_has_state(const lv_obj_t *obj, uint32_t state)
{
  if (obj == NULL)
    {
      return false;
    }

  return lv_obj_has_state(obj, (lv_state_t)state);
}

void lv_cs_obj_set_flex_flow(lv_obj_t *obj, uint32_t flow)
{
#if LV_USE_FLEX
  if (obj != NULL)
    {
      lv_obj_set_flex_flow(obj, (lv_flex_flow_t)flow);
    }
#else
  (void)obj;
  (void)flow;
#endif
}

void lv_cs_obj_set_flex_align(lv_obj_t *obj,
                              uint32_t  main_place,
                              uint32_t  cross_place,
                              uint32_t  track_cross_place)
{
#if LV_USE_FLEX
  if (obj != NULL)
    {
      lv_obj_set_flex_align(obj,
                            (lv_flex_align_t)main_place,
                            (lv_flex_align_t)cross_place,
                            (lv_flex_align_t)track_cross_place);
    }
#else
  (void)obj;
  (void)main_place;
  (void)cross_place;
  (void)track_cross_place;
#endif
}

void lv_cs_obj_set_flex_grow(lv_obj_t *obj, uint8_t grow)
{
#if LV_USE_FLEX
  if (obj != NULL)
    {
      lv_obj_set_flex_grow(obj, grow);
    }
#else
  (void)obj;
  (void)grow;
#endif
}

/*============================================================================
 * Widgets
 *============================================================================*/

lv_obj_t *lv_cs_label_create(lv_obj_t *parent)
{
#if LV_USE_LABEL
  return lv_label_create(parent);
#else
  (void)parent;
  return NULL;
#endif
}

void lv_cs_label_set_text(lv_obj_t *obj, const char *text)
{
#if LV_USE_LABEL
  if (obj != NULL)
    {
      lv_label_set_text(obj, text != NULL ? text : "");
    }
#else
  (void)obj;
  (void)text;
#endif
}

const char *lv_cs_label_get_text(const lv_obj_t *obj)
{
#if LV_USE_LABEL
  if (obj == NULL)
    {
      return NULL;
    }

  return lv_label_get_text(obj);
#else
  (void)obj;
  return NULL;
#endif
}

lv_obj_t *lv_cs_button_create(lv_obj_t *parent)
{
#if LV_USE_BUTTON
  return lv_button_create(parent);
#else
  (void)parent;
  return NULL;
#endif
}

lv_obj_t *lv_cs_slider_create(lv_obj_t *parent)
{
#if LV_USE_SLIDER
  return lv_slider_create(parent);
#else
  (void)parent;
  return NULL;
#endif
}

void lv_cs_slider_set_value(lv_obj_t *obj, int32_t value, bool anim)
{
#if LV_USE_SLIDER
  if (obj != NULL)
    {
      lv_slider_set_value(obj, value, anim ? LV_ANIM_ON : LV_ANIM_OFF);
    }
#else
  (void)obj;
  (void)value;
  (void)anim;
#endif
}

int32_t lv_cs_slider_get_value(const lv_obj_t *obj)
{
#if LV_USE_SLIDER
  return obj != NULL ? lv_slider_get_value(obj) : 0;
#else
  (void)obj;
  return 0;
#endif
}

void lv_cs_slider_set_range(lv_obj_t *obj, int32_t min, int32_t max)
{
#if LV_USE_SLIDER
  if (obj != NULL)
    {
      lv_slider_set_range(obj, min, max);
    }
#else
  (void)obj;
  (void)min;
  (void)max;
#endif
}

void lv_cs_slider_set_min_value(lv_obj_t *obj, int32_t min)
{
#if LV_USE_SLIDER
  if (obj != NULL)
    {
      lv_slider_set_min_value(obj, min);
    }
#else
  (void)obj;
  (void)min;
#endif
}

void lv_cs_slider_set_max_value(lv_obj_t *obj, int32_t max)
{
#if LV_USE_SLIDER
  if (obj != NULL)
    {
      lv_slider_set_max_value(obj, max);
    }
#else
  (void)obj;
  (void)max;
#endif
}

lv_obj_t *lv_cs_bar_create(lv_obj_t *parent)
{
#if LV_USE_BAR
  return lv_bar_create(parent);
#else
  (void)parent;
  return NULL;
#endif
}

void lv_cs_bar_set_value(lv_obj_t *obj, int32_t value, bool anim)
{
#if LV_USE_BAR
  if (obj != NULL)
    {
      lv_bar_set_value(obj, value, anim ? LV_ANIM_ON : LV_ANIM_OFF);
    }
#else
  (void)obj;
  (void)value;
  (void)anim;
#endif
}

int32_t lv_cs_bar_get_value(const lv_obj_t *obj)
{
#if LV_USE_BAR
  return obj != NULL ? lv_bar_get_value(obj) : 0;
#else
  (void)obj;
  return 0;
#endif
}

void lv_cs_bar_set_range(lv_obj_t *obj, int32_t min, int32_t max)
{
#if LV_USE_BAR
  if (obj != NULL)
    {
      lv_bar_set_range(obj, min, max);
    }
#else
  (void)obj;
  (void)min;
  (void)max;
#endif
}

void lv_cs_bar_set_min_value(lv_obj_t *obj, int32_t min)
{
#if LV_USE_BAR
  if (obj != NULL)
    {
      lv_bar_set_min_value(obj, min);
    }
#else
  (void)obj;
  (void)min;
#endif
}

void lv_cs_bar_set_max_value(lv_obj_t *obj, int32_t max)
{
#if LV_USE_BAR
  if (obj != NULL)
    {
      lv_bar_set_max_value(obj, max);
    }
#else
  (void)obj;
  (void)max;
#endif
}

lv_obj_t *lv_cs_switch_create(lv_obj_t *parent)
{
#if LV_USE_SWITCH
  return lv_switch_create(parent);
#else
  (void)parent;
  return NULL;
#endif
}

lv_obj_t *lv_cs_checkbox_create(lv_obj_t *parent)
{
#if LV_USE_CHECKBOX
  return lv_checkbox_create(parent);
#else
  (void)parent;
  return NULL;
#endif
}

void lv_cs_checkbox_set_text(lv_obj_t *obj, const char *text)
{
#if LV_USE_CHECKBOX
  if (obj != NULL)
    {
      lv_checkbox_set_text(obj, text != NULL ? text : "");
    }
#else
  (void)obj;
  (void)text;
#endif
}

const char *lv_cs_checkbox_get_text(const lv_obj_t *obj)
{
#if LV_USE_CHECKBOX
  return obj != NULL ? lv_checkbox_get_text(obj) : NULL;
#else
  (void)obj;
  return NULL;
#endif
}

lv_obj_t *lv_cs_arc_create(lv_obj_t *parent)
{
#if LV_USE_ARC
  return lv_arc_create(parent);
#else
  (void)parent;
  return NULL;
#endif
}

void lv_cs_arc_set_value(lv_obj_t *obj, int32_t value)
{
#if LV_USE_ARC
  if (obj != NULL)
    {
      lv_arc_set_value(obj, value);
    }
#else
  (void)obj;
  (void)value;
#endif
}

int32_t lv_cs_arc_get_value(const lv_obj_t *obj)
{
#if LV_USE_ARC
  return obj != NULL ? lv_arc_get_value(obj) : 0;
#else
  (void)obj;
  return 0;
#endif
}

void lv_cs_arc_set_range(lv_obj_t *obj, int32_t min, int32_t max)
{
#if LV_USE_ARC
  if (obj != NULL)
    {
      lv_arc_set_range(obj, min, max);
    }
#else
  (void)obj;
  (void)min;
  (void)max;
#endif
}

void lv_cs_arc_set_min_value(lv_obj_t *obj, int32_t min)
{
#if LV_USE_ARC
  if (obj != NULL)
    {
      lv_arc_set_min_value(obj, min);
    }
#else
  (void)obj;
  (void)min;
#endif
}

void lv_cs_arc_set_max_value(lv_obj_t *obj, int32_t max)
{
#if LV_USE_ARC
  if (obj != NULL)
    {
      lv_arc_set_max_value(obj, max);
    }
#else
  (void)obj;
  (void)max;
#endif
}

void lv_cs_arc_set_bg_angles(lv_obj_t *obj, int32_t start, int32_t end)
{
#if LV_USE_ARC
  if (obj != NULL)
    {
      lv_arc_set_bg_angles(obj,
                           (lv_value_precise_t)start,
                           (lv_value_precise_t)end);
    }
#else
  (void)obj;
  (void)start;
  (void)end;
#endif
}

void lv_cs_arc_set_rotation(lv_obj_t *obj, int32_t rotation)
{
#if LV_USE_ARC
  if (obj != NULL)
    {
      lv_arc_set_rotation(obj, rotation);
    }
#else
  (void)obj;
  (void)rotation;
#endif
}

lv_obj_t *lv_cs_textarea_create(lv_obj_t *parent)
{
#if LV_USE_TEXTAREA
  return lv_textarea_create(parent);
#else
  (void)parent;
  return NULL;
#endif
}

void lv_cs_textarea_set_text(lv_obj_t *obj, const char *text)
{
#if LV_USE_TEXTAREA
  if (obj != NULL)
    {
      lv_textarea_set_text(obj, text != NULL ? text : "");
    }
#else
  (void)obj;
  (void)text;
#endif
}

const char *lv_cs_textarea_get_text(const lv_obj_t *obj)
{
#if LV_USE_TEXTAREA
  return obj != NULL ? lv_textarea_get_text(obj) : NULL;
#else
  (void)obj;
  return NULL;
#endif
}

void lv_cs_textarea_set_placeholder_text(lv_obj_t *obj, const char *text)
{
#if LV_USE_TEXTAREA
  if (obj != NULL)
    {
      lv_textarea_set_placeholder_text(obj, text != NULL ? text : "");
    }
#else
  (void)obj;
  (void)text;
#endif
}

void lv_cs_textarea_set_one_line(lv_obj_t *obj, bool en)
{
#if LV_USE_TEXTAREA
  if (obj != NULL)
    {
      lv_textarea_set_one_line(obj, en);
    }
#else
  (void)obj;
  (void)en;
#endif
}

void lv_cs_textarea_set_password_mode(lv_obj_t *obj, bool en)
{
#if LV_USE_TEXTAREA
  if (obj != NULL)
    {
      lv_textarea_set_password_mode(obj, en);
    }
#else
  (void)obj;
  (void)en;
#endif
}

void lv_cs_textarea_set_max_length(lv_obj_t *obj, uint32_t max_len)
{
#if LV_USE_TEXTAREA
  if (obj != NULL)
    {
      lv_textarea_set_max_length(obj, max_len);
    }
#else
  (void)obj;
  (void)max_len;
#endif
}

lv_obj_t *lv_cs_dropdown_create(lv_obj_t *parent)
{
#if LV_USE_DROPDOWN
  return lv_dropdown_create(parent);
#else
  (void)parent;
  return NULL;
#endif
}

void lv_cs_dropdown_set_options(lv_obj_t *obj, const char *options)
{
#if LV_USE_DROPDOWN
  if (obj != NULL)
    {
      lv_dropdown_set_options(obj, options != NULL ? options : "");
    }
#else
  (void)obj;
  (void)options;
#endif
}

void lv_cs_dropdown_set_selected(lv_obj_t *obj, uint32_t index)
{
#if LV_USE_DROPDOWN
  if (obj != NULL)
    {
      lv_dropdown_set_selected(obj, index);
    }
#else
  (void)obj;
  (void)index;
#endif
}

uint32_t lv_cs_dropdown_get_selected(const lv_obj_t *obj)
{
#if LV_USE_DROPDOWN
  return obj != NULL ? lv_dropdown_get_selected(obj) : 0u;
#else
  (void)obj;
  return 0u;
#endif
}

uint32_t lv_cs_dropdown_get_option_count(const lv_obj_t *obj)
{
#if LV_USE_DROPDOWN
  return obj != NULL ? lv_dropdown_get_option_count(obj) : 0u;
#else
  (void)obj;
  return 0u;
#endif
}

lv_obj_t *lv_cs_roller_create(lv_obj_t *parent)
{
#if LV_USE_ROLLER
  return lv_roller_create(parent);
#else
  (void)parent;
  return NULL;
#endif
}

void lv_cs_roller_set_options(lv_obj_t   *obj,
                              const char *options,
                              uint32_t    mode)
{
#if LV_USE_ROLLER
  if (obj != NULL)
    {
      lv_roller_set_options(obj,
                            options != NULL ? options : "",
                            (lv_roller_mode_t)mode);
    }
#else
  (void)obj;
  (void)options;
  (void)mode;
#endif
}

void lv_cs_roller_set_selected(lv_obj_t *obj, uint32_t index, bool anim)
{
#if LV_USE_ROLLER
  if (obj != NULL)
    {
      lv_roller_set_selected(obj, index, anim ? LV_ANIM_ON : LV_ANIM_OFF);
    }
#else
  (void)obj;
  (void)index;
  (void)anim;
#endif
}

uint32_t lv_cs_roller_get_selected(const lv_obj_t *obj)
{
#if LV_USE_ROLLER
  return obj != NULL ? lv_roller_get_selected(obj) : 0u;
#else
  (void)obj;
  return 0u;
#endif
}

void lv_cs_roller_set_visible_row_count(lv_obj_t *obj, uint32_t count)
{
#if LV_USE_ROLLER
  if (obj != NULL)
    {
      lv_roller_set_visible_row_count(obj, count);
    }
#else
  (void)obj;
  (void)count;
#endif
}

lv_obj_t *lv_cs_spinner_create(lv_obj_t *parent)
{
#if LV_USE_SPINNER
  return lv_spinner_create(parent);
#else
  (void)parent;
  return NULL;
#endif
}

void lv_cs_spinner_set_anim_params(lv_obj_t *obj,
                                   uint32_t  duration_ms,
                                   uint32_t  arc_angle)
{
#if LV_USE_SPINNER
  if (obj != NULL)
    {
      lv_spinner_set_anim_params(obj, duration_ms, arc_angle);
    }
#else
  (void)obj;
  (void)duration_ms;
  (void)arc_angle;
#endif
}

/*============================================================================
 * Event Bridge
 *============================================================================*/

typedef struct lv_cs_event_node
{
  lv_cs_event_fn cb;
  intptr_t       user_id;
} lv_cs_event_node;

static void lv_cs_event_dispatch_cb(lv_event_t *e)
{
  lv_cs_event_node *node = (lv_cs_event_node *)lv_event_get_user_data(e);
  lv_event_code_t code;
  lv_obj_t *target;

  if (node == NULL || node->cb == NULL)
    {
      return;
    }

  code   = lv_event_get_code(e);
  target = lv_event_get_target_obj(e);
  node->cb(e, (uint32_t)code, target, node->user_id);
}

static void lv_cs_event_delete_cb(lv_event_t *e)
{
  lv_cs_event_node *node = (lv_cs_event_node *)lv_event_get_user_data(e);
  lv_cs_event_fn cb;
  intptr_t user_id;
  lv_obj_t *target;

  if (node == NULL)
    {
      return;
    }

  cb      = node->cb;
  user_id = node->user_id;
  target  = lv_event_get_target_obj(e);
  lv_free(node);

  if (cb != NULL)
    {
      cb(e, (uint32_t)LV_EVENT_DELETE, target, user_id);
    }
}

static void lv_cs_event_combined_cb(lv_event_t *e)
{
  lv_cs_event_node *node = (lv_cs_event_node *)lv_event_get_user_data(e);
  lv_event_code_t code;
  lv_obj_t *target;

  if (node == NULL)
    {
      return;
    }

  code   = lv_event_get_code(e);
  target = lv_event_get_target_obj(e);

  if (code == LV_EVENT_DELETE)
    {
      lv_cs_event_fn cb = node->cb;
      intptr_t user_id  = node->user_id;

      lv_free(node);
      if (cb != NULL)
        {
          cb(e, (uint32_t)code, target, user_id);
        }
      return;
    }

  if (node->cb != NULL)
    {
      node->cb(e, (uint32_t)code, target, node->user_id);
    }
}

lv_event_dsc_t *lv_cs_obj_add_event_cb(lv_obj_t      *obj,
                                       lv_cs_event_fn cb,
                                       uint32_t       filter_code,
                                       intptr_t       user_id)
{
  lv_cs_event_node *node;
  lv_event_dsc_t *dsc;

  if (obj == NULL || cb == NULL ||
      (filter_code & (uint32_t)LV_EVENT_MARKED_DELETING) != 0u)
    {
      return NULL;
    }

  node = (lv_cs_event_node *)lv_malloc(sizeof(lv_cs_event_node));
  if (node == NULL)
    {
      return NULL;
    }

  node->cb      = cb;
  node->user_id = user_id;

  if ((filter_code & ~(uint32_t)LV_EVENT_PREPROCESS) == (uint32_t)LV_EVENT_ALL ||
      (filter_code & ~(uint32_t)LV_EVENT_PREPROCESS) == (uint32_t)LV_EVENT_DELETE)
    {
      dsc = lv_obj_add_event_cb(obj,
                                lv_cs_event_combined_cb,
                                (lv_event_code_t)filter_code,
                                node);
      if (dsc == NULL)
        {
          lv_free(node);
        }
      return dsc;
    }

  dsc = lv_obj_add_event_cb(obj,
                            lv_cs_event_dispatch_cb,
                            (lv_event_code_t)filter_code,
                            node);
  if (dsc == NULL)
    {
      lv_free(node);
      return NULL;
    }

  if (lv_obj_add_event_cb(obj,
                          lv_cs_event_delete_cb,
                          LV_EVENT_DELETE,
                          node) == NULL)
    {
      (void)lv_obj_remove_event_dsc(obj, dsc);
      lv_free(node);
      return NULL;
    }

  return dsc;
}
