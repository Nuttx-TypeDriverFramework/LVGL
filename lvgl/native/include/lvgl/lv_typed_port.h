#ifndef LVGL_LV_TYPED_PORT_H
#define LVGL_LV_TYPED_PORT_H

#include <lvgl/lvgl.h>
#include <nuttx/typed/display.h>
#include <nuttx/typed/input.h>
#include <nuttx/typed/surface.h>
#include <nuttx/typed/types.h>
#include <stdbool.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

typedef struct lv_typed_config
{
  const os_display_alias *display_alias;
  const char             *display_path;
  const os_input_alias   *touch_alias;
  const char             *touch_path;
  const char             *external_heap_window_name;
  uint32_t                brightness_ppm;
  uint32_t                present_timeout_ms;
  bool                    enable_auto_external_dma_heap;
} lv_typed_config;

typedef struct lv_typed_context lv_typed_context;

os_result lv_typed_init(const lv_typed_config *cfg, lv_typed_context **out_ctx);
void      lv_typed_deinit(lv_typed_context *ctx);

lv_display_t   *lv_typed_get_display(const lv_typed_context *ctx);
lv_indev_t     *lv_typed_get_touch_indev(const lv_typed_context *ctx);
os_display      lv_typed_get_os_display(const lv_typed_context *ctx);
os_input        lv_typed_get_os_input(const lv_typed_context *ctx);
os_pixel_format lv_typed_get_pixel_format(const lv_typed_context *ctx);
uint16_t        lv_typed_get_width(const lv_typed_context *ctx);
uint16_t        lv_typed_get_height(const lv_typed_context *ctx);
uint64_t        lv_typed_get_frame_count(const lv_typed_context *ctx);
bool            lv_typed_has_touch(const lv_typed_context *ctx);

#ifdef __cplusplus
}
#endif

#endif /* LVGL_LV_TYPED_PORT_H */
