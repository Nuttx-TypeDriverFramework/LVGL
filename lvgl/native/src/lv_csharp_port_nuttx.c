#include <nuttx/config.h>

#include <lvgl/lv_csharp_shim.h>
#include <lvgl/lv_typed_port.h>

#include <stddef.h>
#include <stdint.h>
#include <string.h>

/*============================================================================
 * NuttX Typed Port Lifecycle Bridge for C# Bindings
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
  if (g_cs_port_ctx == NULL)
    {
      return 0u;
    }

  return lv_timer_handler();
}

void lv_cs_port_tick_inc(uint32_t ms)
{
  if (g_cs_port_ctx == NULL)
    {
      return;
    }

  lv_tick_inc(ms);
}
