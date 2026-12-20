#ifndef LVGL_LV_CSHARP_SHIM_H
#define LVGL_LV_CSHARP_SHIM_H

#include <lvgl/lvgl.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

/*============================================================================
 * Port & Event Loop
 *============================================================================*/

int32_t   lv_cs_port_init(const char *display_path,
                          const char *input_path);
void      lv_cs_port_deinit(void);
uint32_t  lv_cs_port_timer_handler(void);
void      lv_cs_port_tick_inc(uint32_t ms);
lv_obj_t *lv_cs_screen_active(void);
void      lv_cs_screen_load(lv_obj_t *scr);

/*============================================================================
 * Styles
 *============================================================================*/

lv_style_t *lv_cs_style_create(void);
void        lv_cs_style_delete(lv_style_t *style);
void        lv_cs_style_set_bg_color_hex(lv_style_t *style, uint32_t hex);
void        lv_cs_style_set_text_color_hex(lv_style_t *style, uint32_t hex);
void        lv_cs_style_set_border_color_hex(lv_style_t *style, uint32_t hex);
void        lv_cs_style_set_bg_opa(lv_style_t *style, uint8_t opa);
void        lv_cs_style_set_radius(lv_style_t *style, int32_t radius);
void        lv_cs_style_set_border_width(lv_style_t *style, int32_t width);
void        lv_cs_style_set_pad_all(lv_style_t *style, int32_t pad);
void        lv_cs_style_set_pad_row(lv_style_t *style, int32_t pad);
void        lv_cs_style_set_pad_column(lv_style_t *style, int32_t pad);
void        lv_cs_obj_add_style(lv_obj_t         *obj,
                                const lv_style_t *style,
                                uint32_t          selector);

/*============================================================================
 * Object Inline Style Shortcuts
 *============================================================================*/

void lv_cs_obj_set_style_bg_color_hex(lv_obj_t *obj,
                                      uint32_t  hex,
                                      uint32_t  selector);
void lv_cs_obj_set_style_text_color_hex(lv_obj_t *obj,
                                        uint32_t  hex,
                                        uint32_t  selector);
void lv_cs_obj_set_style_bg_opa(lv_obj_t *obj,
                                uint8_t   opa,
                                uint32_t  selector);
void lv_cs_obj_set_style_radius(lv_obj_t *obj,
                                int32_t   radius,
                                uint32_t  selector);
void lv_cs_obj_set_style_pad_all(lv_obj_t *obj,
                                 int32_t   pad,
                                 uint32_t  selector);
void lv_cs_obj_set_style_pad_row(lv_obj_t *obj,
                                 int32_t   pad,
                                 uint32_t  selector);
void lv_cs_obj_set_style_pad_column(lv_obj_t *obj,
                                    int32_t   pad,
                                    uint32_t  selector);
void lv_cs_obj_set_style_border_width(lv_obj_t *obj,
                                      int32_t   width,
                                      uint32_t  selector);
void lv_cs_obj_set_style_border_color_hex(lv_obj_t *obj,
                                          uint32_t  hex,
                                          uint32_t  selector);
void lv_cs_obj_set_style_text_font_size(lv_obj_t *obj,
                                        uint32_t  font_size,
                                        uint32_t  selector);

/*============================================================================
 * Base Object Operations
 *============================================================================*/

lv_obj_t *lv_cs_obj_create(lv_obj_t *parent);
void      lv_cs_obj_delete(lv_obj_t *obj);
void      lv_cs_obj_clean(lv_obj_t *obj);
void      lv_cs_obj_set_pos(lv_obj_t *obj, int32_t x, int32_t y);
void      lv_cs_obj_set_x(lv_obj_t *obj, int32_t x);
void      lv_cs_obj_set_y(lv_obj_t *obj, int32_t y);
void      lv_cs_obj_set_size(lv_obj_t *obj, int32_t w, int32_t h);
void      lv_cs_obj_set_width(lv_obj_t *obj, int32_t w);
void      lv_cs_obj_set_height(lv_obj_t *obj, int32_t h);
void      lv_cs_obj_align(lv_obj_t *obj,
                          uint32_t  align,
                          int32_t   x_ofs,
                          int32_t   y_ofs);
void      lv_cs_obj_center(lv_obj_t *obj);
void      lv_cs_obj_add_flag(lv_obj_t *obj, uint32_t flag);
void      lv_cs_obj_remove_flag(lv_obj_t *obj, uint32_t flag);
bool      lv_cs_obj_has_flag(const lv_obj_t *obj, uint32_t flag);
void      lv_cs_obj_add_state(lv_obj_t *obj, uint32_t state);
void      lv_cs_obj_remove_state(lv_obj_t *obj, uint32_t state);
bool      lv_cs_obj_has_state(const lv_obj_t *obj, uint32_t state);
void      lv_cs_obj_set_flex_flow(lv_obj_t *obj, uint32_t flow);
void      lv_cs_obj_set_flex_align(lv_obj_t *obj,
                                   uint32_t  main_place,
                                   uint32_t  cross_place,
                                   uint32_t  track_cross_place);
void      lv_cs_obj_set_flex_grow(lv_obj_t *obj, uint8_t grow);

/*============================================================================
 * Widgets
 *============================================================================*/

lv_obj_t   *lv_cs_label_create(lv_obj_t *parent);
void        lv_cs_label_set_text(lv_obj_t *obj, const char *text);
const char *lv_cs_label_get_text(const lv_obj_t *obj);

lv_obj_t *lv_cs_button_create(lv_obj_t *parent);

lv_obj_t *lv_cs_slider_create(lv_obj_t *parent);
void      lv_cs_slider_set_value(lv_obj_t *obj, int32_t value, bool anim);
int32_t   lv_cs_slider_get_value(const lv_obj_t *obj);
void      lv_cs_slider_set_range(lv_obj_t *obj, int32_t min, int32_t max);
void      lv_cs_slider_set_min_value(lv_obj_t *obj, int32_t min);
void      lv_cs_slider_set_max_value(lv_obj_t *obj, int32_t max);

lv_obj_t *lv_cs_bar_create(lv_obj_t *parent);
void      lv_cs_bar_set_value(lv_obj_t *obj, int32_t value, bool anim);
int32_t   lv_cs_bar_get_value(const lv_obj_t *obj);
void      lv_cs_bar_set_range(lv_obj_t *obj, int32_t min, int32_t max);
void      lv_cs_bar_set_min_value(lv_obj_t *obj, int32_t min);
void      lv_cs_bar_set_max_value(lv_obj_t *obj, int32_t max);

lv_obj_t *lv_cs_switch_create(lv_obj_t *parent);

lv_obj_t   *lv_cs_checkbox_create(lv_obj_t *parent);
void        lv_cs_checkbox_set_text(lv_obj_t *obj, const char *text);
const char *lv_cs_checkbox_get_text(const lv_obj_t *obj);

lv_obj_t *lv_cs_arc_create(lv_obj_t *parent);
void      lv_cs_arc_set_value(lv_obj_t *obj, int32_t value);
int32_t   lv_cs_arc_get_value(const lv_obj_t *obj);
void      lv_cs_arc_set_range(lv_obj_t *obj, int32_t min, int32_t max);
void      lv_cs_arc_set_min_value(lv_obj_t *obj, int32_t min);
void      lv_cs_arc_set_max_value(lv_obj_t *obj, int32_t max);
void      lv_cs_arc_set_bg_angles(lv_obj_t *obj, int32_t start, int32_t end);
void      lv_cs_arc_set_rotation(lv_obj_t *obj, int32_t rotation);

lv_obj_t   *lv_cs_textarea_create(lv_obj_t *parent);
void        lv_cs_textarea_set_text(lv_obj_t *obj, const char *text);
const char *lv_cs_textarea_get_text(const lv_obj_t *obj);
void        lv_cs_textarea_set_placeholder_text(lv_obj_t   *obj,
                                                const char *text);
void        lv_cs_textarea_set_one_line(lv_obj_t *obj, bool en);
void        lv_cs_textarea_set_password_mode(lv_obj_t *obj, bool en);
void        lv_cs_textarea_set_max_length(lv_obj_t *obj, uint32_t max_len);

lv_obj_t *lv_cs_dropdown_create(lv_obj_t *parent);
void      lv_cs_dropdown_set_options(lv_obj_t *obj, const char *options);
void      lv_cs_dropdown_set_selected(lv_obj_t *obj, uint32_t index);
uint32_t  lv_cs_dropdown_get_selected(const lv_obj_t *obj);
uint32_t  lv_cs_dropdown_get_option_count(const lv_obj_t *obj);

lv_obj_t *lv_cs_roller_create(lv_obj_t *parent);
void      lv_cs_roller_set_options(lv_obj_t   *obj,
                                   const char *options,
                                   uint32_t    mode);
void      lv_cs_roller_set_selected(lv_obj_t *obj, uint32_t index, bool anim);
uint32_t  lv_cs_roller_get_selected(const lv_obj_t *obj);
void      lv_cs_roller_set_visible_row_count(lv_obj_t *obj, uint32_t count);

lv_obj_t *lv_cs_spinner_create(lv_obj_t *parent);
void      lv_cs_spinner_set_anim_params(lv_obj_t *obj,
                                        uint32_t  duration_ms,
                                        uint32_t  arc_angle);

/*============================================================================
 * Event Bridge
 *============================================================================*/

typedef void (*lv_cs_event_fn)(lv_event_t *e,
                               uint32_t    event_code,
                               lv_obj_t   *target,
                               intptr_t    user_id);

lv_event_dsc_t *lv_cs_obj_add_event_cb(lv_obj_t      *obj,
                                       lv_cs_event_fn cb,
                                       uint32_t       filter_code,
                                       intptr_t       user_id);

#ifdef __cplusplus
}
#endif

#endif /* LVGL_LV_CSHARP_SHIM_H */
