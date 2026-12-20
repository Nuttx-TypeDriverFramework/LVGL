if(NOT CONFIG_LVGL)
  return()
endif()

set(LVGL_UPSTREAM_DIR "${CMAKE_CURRENT_SOURCE_DIR}/third_party/lvgl")
set(LVGL_SRC_DIR "${LVGL_UPSTREAM_DIR}/src")

# Collect pure-C embedded software core sources from upstream LVGL v9.6.1.
file(GLOB_RECURSE LVGL_UPSTREAM_SRCS CONFIGURE_DEPENDS
  "${LVGL_SRC_DIR}/*.c")

# Exclude host/legacy drivers, vendor GPU backends, and arch-specific SIMD blends.
list(FILTER LVGL_UPSTREAM_SRCS EXCLUDE REGEX "/src/drivers/")
list(FILTER LVGL_UPSTREAM_SRCS EXCLUDE REGEX "/src/draw/(dma2d|espressif|eve|nanovg|nema_gfx|nxp|opengles|renesas|sdl|sifli|vg_lite)/")
list(FILTER LVGL_UPSTREAM_SRCS EXCLUDE REGEX "/src/draw/sw/blend/(arm2d|helium|neon|riscv_v|sve2)/")

set(LVGL_PORT_SRCS
  "${CMAKE_CURRENT_SOURCE_DIR}/native/src/lv_typed_port.c"
  "${CMAKE_CURRENT_SOURCE_DIR}/native/src/lv_csharp_port_nuttx.c"
  "${CMAKE_CURRENT_SOURCE_DIR}/native/src/lv_csharp_shim.c")

# Keep upstream LVGL warning-tolerant while enforcing strict warnings on our port.
set_source_files_properties(${LVGL_UPSTREAM_SRCS} PROPERTIES
  COMPILE_OPTIONS "-Wno-error")
set_source_files_properties(${LVGL_PORT_SRCS} PROPERTIES
  COMPILE_OPTIONS "-Wall;-Wextra;-Werror")

add_library(LVGL__lvgl STATIC
  ${LVGL_UPSTREAM_SRCS}
  ${LVGL_PORT_SRCS})
add_library(LVGL::lvgl ALIAS LVGL__lvgl)

target_link_libraries(LVGL__lvgl PUBLIC NuttxBuild::DriverPublic)

# LV_CONF_KCONFIG_EXTERNAL_INCLUDE is required in addition to LV_KCONFIG_IGNORE
# because upstream lv_conf_kconfig.h:23-34 runs its __NuttX__ Kconfig version
# check before the LV_KCONFIG_IGNORE guard at line 280.
target_compile_definitions(LVGL__lvgl PUBLIC
  LV_CONF_INCLUDE_SIMPLE
  LV_KCONFIG_IGNORE
  "LV_CONF_KCONFIG_EXTERNAL_INCLUDE=<nuttx/config.h>")

target_include_directories(LVGL__lvgl PUBLIC
  "${CMAKE_CURRENT_SOURCE_DIR}/native/include"
  "${CMAKE_CURRENT_SOURCE_DIR}/native/include/lvgl"
  "${LVGL_UPSTREAM_DIR}"
  "${LVGL_UPSTREAM_DIR}/include")

if(CONFIG_LVGL_DEMO)
  nuttx_add_application(
    NAME lvgl_demo
    SRCS "${CMAKE_CURRENT_SOURCE_DIR}/demo/lvgl_demo_main.c"
    STACKSIZE 16384
    PRIORITY 100
    COMPILE_FLAGS -Wall -Wextra -Werror)
  target_link_libraries(apps_lvgl_demo PRIVATE LVGL::lvgl)
endif()
