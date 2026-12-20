/**
 * @file lv_conf.h
 * Standalone PC Simulator LVGL v9.6.1 configuration (zero NuttX dependencies).
 */

#ifndef LV_CONF_H
#define LV_CONF_H

/*============================================================================
 * MEMORY AND STANDARD LIBRARY
 *============================================================================*/

#define LV_USE_STDLIB_MALLOC    LV_STDLIB_CLIB
#define LV_USE_STDLIB_STRING    LV_STDLIB_CLIB
#define LV_USE_STDLIB_SPRINTF   LV_STDLIB_CLIB

/*============================================================================
 * OPERATING SYSTEM & WINDOW BACKEND
 *============================================================================*/

#if defined(LVGL_SIM_BACKEND_WIN32)
#  define LV_USE_WINDOWS        1
#  define LV_USE_SDL            0
#  define LV_USE_OS             LV_OS_WINDOWS
#elif defined(LVGL_SIM_BACKEND_SDL2)
#  define LV_USE_WINDOWS        0
#  define LV_USE_SDL            1
#  define LV_SDL_DIRECT_EXIT    0
#  define LV_USE_OS             LV_OS_NONE
#else
#  define LV_USE_WINDOWS        0
#  define LV_USE_SDL            0
#  define LV_USE_OS             LV_OS_NONE
#endif

/*============================================================================
 * RENDERING CONFIGURATION
 *============================================================================*/

#define LV_COLOR_FORMAT_DEFAULT LV_COLOR_FORMAT_XRGB8888
#define LV_DEF_REFR_PERIOD      16
#define LV_BIG_ENDIAN_SYSTEM    0

#define LV_USE_DRAW_SW          1
#define LV_USE_DRAW_SW_ASM      LV_DRAW_SW_ASM_NONE

/*============================================================================
 * LOGGING & PERFORMANCE MONITOR
 *============================================================================*/

#define LV_USE_LOG              1
#define LV_LOG_LEVEL            LV_LOG_LEVEL_WARN
#define LV_LOG_PRINTF           1

#define LV_USE_SYSMON           0
#define LV_USE_PERF_MONITOR     0

/*============================================================================
 * FONTS
 *============================================================================*/

#define LV_FONT_MONTSERRAT_14   1
#define LV_FONT_MONTSERRAT_16   1
#define LV_FONT_MONTSERRAT_20   1
#define LV_FONT_MONTSERRAT_24   1
#define LV_FONT_DEFAULT         &lv_font_montserrat_16

/*============================================================================
 * LAYOUTS & THEMES
 *============================================================================*/

#define LV_USE_FLEX             1
#define LV_USE_GRID             1
#define LV_USE_THEME_DEFAULT    1
#define LV_THEME_DEFAULT_DARK   1

/*============================================================================
 * WIDGETS
 *============================================================================*/

#define LV_USE_ARC              1
#define LV_USE_BAR              1
#define LV_USE_BUTTON           1
#define LV_USE_BUTTONMATRIX     1
#define LV_USE_CHECKBOX         1
#define LV_USE_DROPDOWN         1
#define LV_USE_LABEL            1
#define LV_USE_LED              1
#define LV_USE_LINE             1
#define LV_USE_ROLLER           1
#define LV_USE_SLIDER           1
#define LV_USE_SPINNER          1
#define LV_USE_SWITCH           1
#define LV_USE_TEXTAREA         1

#endif /* LV_CONF_H */
