#ifndef LVGL_SIM_LV_SIM_HOST_H
#define LVGL_SIM_LV_SIM_HOST_H

#include <lvgl/lv_csharp_shim.h>
#include <stdbool.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

int32_t  lv_cs_sim_init_window(int32_t width, int32_t height, const char *title);
int32_t  lv_cs_sim_init_headless(int32_t width, int32_t height);
uint32_t lv_cs_sim_step(void);
bool     lv_cs_sim_is_open(void);
void     lv_cs_sim_deinit(void);
void     lv_cs_sim_send_event(lv_obj_t *obj, uint32_t event_code);
void     lv_cs_sim_lock(void);
void     lv_cs_sim_unlock(void);

#ifdef __cplusplus
}
#endif

#endif /* LVGL_SIM_LV_SIM_HOST_H */
