/**
 * @file lv_conf.h
 * Minimal chip-agnostic LVGL v9.6.1 configuration for NuttX Typed Driver Framework.
 */

#ifndef LV_CONF_H
#define LV_CONF_H

#ifndef __ASSEMBLY__
#  include <nuttx/config.h>
#endif

/* Optional user override header is included first; all defaults below are
 * guarded by #ifndef so custom overrides never trigger -Wmacro-redefined.
 */
#if defined(CONFIG_LVGL_USER_CONF) && CONFIG_LVGL_USER_CONF
#  include <lv_conf_user.h>
#endif

/*============================================================================
 * MEMORY AND STANDARD LIBRARY
 *============================================================================*/

#ifndef LV_USE_STDLIB_MALLOC
#  define LV_USE_STDLIB_MALLOC    LV_STDLIB_BUILTIN
#endif
#ifndef LV_USE_STDLIB_STRING
#  define LV_USE_STDLIB_STRING    LV_STDLIB_BUILTIN
#endif
#ifndef LV_USE_STDLIB_SPRINTF
#  define LV_USE_STDLIB_SPRINTF   LV_STDLIB_BUILTIN
#endif

#ifndef CONFIG_LVGL_MEM_SIZE_KB
#  define CONFIG_LVGL_MEM_SIZE_KB 128
#endif

#ifndef LV_MEM_SIZE
#  define LV_MEM_SIZE             ((size_t)(CONFIG_LVGL_MEM_SIZE_KB) * 1024U)
#endif
#ifndef LV_MEM_ADR
#  define LV_MEM_ADR              0x0
#endif

/*============================================================================
 * OPERATING SYSTEM
 *============================================================================*/

#ifndef LV_USE_OS
#  define LV_USE_OS               LV_OS_NONE
#endif

/*============================================================================
 * RENDERING CONFIGURATION
 *============================================================================*/

/* Runtime display port negotiates RGB565 / XRGB8888 / RGB888 dynamically via
 * lv_display_set_color_format(). Defining LV_COLOR_FORMAT_DEFAULT here avoids
 * the v9.6.1 deprecation warning on LV_COLOR_DEPTH while deriving depth = 16.
 */
#ifndef LV_COLOR_FORMAT_DEFAULT
#  define LV_COLOR_FORMAT_DEFAULT LV_COLOR_FORMAT_RGB565
#endif
#ifndef LV_DEF_REFR_PERIOD
#  define LV_DEF_REFR_PERIOD      16
#endif

#ifndef LV_BIG_ENDIAN_SYSTEM
#  ifdef CONFIG_ENDIAN_BIG
#    define LV_BIG_ENDIAN_SYSTEM  1
#  else
#    define LV_BIG_ENDIAN_SYSTEM  0
#  endif
#endif

#ifndef LV_USE_DRAW_SW
#  define LV_USE_DRAW_SW          1
#endif
#ifndef LV_USE_DRAW_SW_ASM
#  define LV_USE_DRAW_SW_ASM      LV_DRAW_SW_ASM_NONE
#endif

/*============================================================================
 * LOGGING & PERFORMANCE MONITOR
 *============================================================================*/

#ifndef CONFIG_LVGL_LOG_LEVEL
#  define CONFIG_LVGL_LOG_LEVEL 2
#endif

#ifndef LV_USE_LOG
#  if CONFIG_LVGL_LOG_LEVEL <= 0
#    define LV_USE_LOG            0
#  else
#    define LV_USE_LOG            1
#  endif
#endif

#ifndef LV_LOG_LEVEL
#  if CONFIG_LVGL_LOG_LEVEL <= 0
#    define LV_LOG_LEVEL          LV_LOG_LEVEL_NONE
#  elif CONFIG_LVGL_LOG_LEVEL == 1
#    define LV_LOG_LEVEL          LV_LOG_LEVEL_ERROR
#  elif CONFIG_LVGL_LOG_LEVEL == 2
#    define LV_LOG_LEVEL          LV_LOG_LEVEL_WARN
#  else
#    define LV_LOG_LEVEL          LV_LOG_LEVEL_INFO
#  endif
#endif
#ifndef LV_LOG_PRINTF
#  define LV_LOG_PRINTF           1
#endif

#if defined(CONFIG_LVGL_PERF_MONITOR) && CONFIG_LVGL_PERF_MONITOR
#  ifndef LV_USE_SYSMON
#    define LV_USE_SYSMON         1
#  endif
#  ifndef LV_USE_PERF_MONITOR
#    define LV_USE_PERF_MONITOR   1
#  endif
#else
#  ifndef LV_USE_SYSMON
#    define LV_USE_SYSMON         0
#  endif
#  ifndef LV_USE_PERF_MONITOR
#    define LV_USE_PERF_MONITOR   0
#  endif
#endif

/*============================================================================
 * FONTS
 *============================================================================*/

#ifndef LV_FONT_MONTSERRAT_14
#  if defined(CONFIG_LVGL_FONT_14) && CONFIG_LVGL_FONT_14
#    define LV_FONT_MONTSERRAT_14 1
#  else
#    define LV_FONT_MONTSERRAT_14 0
#  endif
#endif

#ifndef LV_FONT_MONTSERRAT_16
#  if defined(CONFIG_LVGL_FONT_16) && CONFIG_LVGL_FONT_16
#    define LV_FONT_MONTSERRAT_16 1
#  else
#    define LV_FONT_MONTSERRAT_16 0
#  endif
#endif

#ifndef LV_FONT_MONTSERRAT_20
#  if defined(CONFIG_LVGL_FONT_20) && CONFIG_LVGL_FONT_20
#    define LV_FONT_MONTSERRAT_20 1
#  else
#    define LV_FONT_MONTSERRAT_20 0
#  endif
#endif

#ifndef LV_FONT_MONTSERRAT_24
#  if defined(CONFIG_LVGL_FONT_24) && CONFIG_LVGL_FONT_24
#    define LV_FONT_MONTSERRAT_24 1
#  else
#    define LV_FONT_MONTSERRAT_24 0
#  endif
#endif

#ifndef LV_FONT_DEFAULT
#  if LV_FONT_MONTSERRAT_16
#    define LV_FONT_DEFAULT       &lv_font_montserrat_16
#  elif LV_FONT_MONTSERRAT_14
#    define LV_FONT_DEFAULT       &lv_font_montserrat_14
#  elif LV_FONT_MONTSERRAT_20
#    define LV_FONT_DEFAULT       &lv_font_montserrat_20
#  elif LV_FONT_MONTSERRAT_24
#    define LV_FONT_DEFAULT       &lv_font_montserrat_24
#  else
#    undef LV_FONT_MONTSERRAT_14
#    define LV_FONT_MONTSERRAT_14 1
#    define LV_FONT_DEFAULT       &lv_font_montserrat_14
#  endif
#endif

/*============================================================================
 * LAYOUTS & THEMES
 *============================================================================*/

#ifndef LV_USE_FLEX
#  define LV_USE_FLEX             1
#endif
#ifndef LV_USE_GRID
#  define LV_USE_GRID             1
#endif
#ifndef LV_USE_THEME_DEFAULT
#  define LV_USE_THEME_DEFAULT    1
#endif
#ifndef LV_THEME_DEFAULT_DARK
#  define LV_THEME_DEFAULT_DARK   1
#endif

/*============================================================================
 * WIDGETS
 *============================================================================*/

#ifndef LV_USE_ARC
#  define LV_USE_ARC              1
#endif
#ifndef LV_USE_BAR
#  define LV_USE_BAR              1
#endif
#ifndef LV_USE_BUTTON
#  define LV_USE_BUTTON           1
#endif
#ifndef LV_USE_BUTTONMATRIX
#  define LV_USE_BUTTONMATRIX     1
#endif
#ifndef LV_USE_LABEL
#  define LV_USE_LABEL            1
#endif
#ifndef LV_USE_LED
#  define LV_USE_LED              1
#endif
#ifndef LV_USE_LINE
#  define LV_USE_LINE             1
#endif
#ifndef LV_USE_SLIDER
#  define LV_USE_SLIDER           1
#endif
#ifndef LV_USE_SWITCH
#  define LV_USE_SWITCH           1
#endif

#endif /* LV_CONF_H */
