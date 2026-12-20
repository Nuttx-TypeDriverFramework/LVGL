cmake_minimum_required(VERSION 3.21)
project(lvgl_dotnet_host LANGUAGES C)

set(CMAKE_C_STANDARD 11)
set(CMAKE_C_STANDARD_REQUIRED ON)
set(CMAKE_C_EXTENSIONS OFF)

set(LVGL_SIM_BACKEND "AUTO" CACHE STRING "Window backend: AUTO, WIN32, or SDL2")
set_property(CACHE LVGL_SIM_BACKEND PROPERTY STRINGS AUTO WIN32 SDL2)

string(TOUPPER "${LVGL_SIM_BACKEND}" LVGL_SIM_BACKEND_UPPER)

if(LVGL_SIM_BACKEND_UPPER STREQUAL "AUTO")
  find_package(SDL2 QUIET)
  if(SDL2_FOUND)
    set(LVGL_SIM_RESOLVED_BACKEND "SDL2")
  elseif(WIN32)
    set(LVGL_SIM_RESOLVED_BACKEND "WIN32")
  else()
    message(FATAL_ERROR "SDL2 was not found and WIN32 backend is unavailable on this host. Install SDL2 or pass -DLVGL_SIM_BACKEND=SDL2.")
  endif()
elseif(LVGL_SIM_BACKEND_UPPER STREQUAL "SDL2")
  find_package(SDL2 REQUIRED)
  set(LVGL_SIM_RESOLVED_BACKEND "SDL2")
elseif(LVGL_SIM_BACKEND_UPPER STREQUAL "WIN32")
  if(NOT WIN32)
    message(FATAL_ERROR "LVGL_SIM_BACKEND=WIN32 is only supported on Windows.")
  endif()
  set(LVGL_SIM_RESOLVED_BACKEND "WIN32")
else()
  message(FATAL_ERROR "Unsupported LVGL_SIM_BACKEND='${LVGL_SIM_BACKEND}'. Expected AUTO, WIN32, or SDL2.")
endif()

message(STATUS "LVGL PC Simulator backend: ${LVGL_SIM_RESOLVED_BACKEND}")

get_filename_component(LVGL_MODULE_DIR "${CMAKE_CURRENT_SOURCE_DIR}/../../lvgl" ABSOLUTE)
set(LVGL_UPSTREAM_DIR "${LVGL_MODULE_DIR}/third_party/lvgl")
set(LVGL_SRC_DIR "${LVGL_UPSTREAM_DIR}/src")

# Collect upstream LVGL v9.6.1 pure-C core sources directly (zero copy).
file(GLOB_RECURSE LVGL_UPSTREAM_SRCS CONFIGURE_DEPENDS
  "${LVGL_SRC_DIR}/*.c")

list(FILTER LVGL_UPSTREAM_SRCS EXCLUDE REGEX "/src/drivers/")
list(FILTER LVGL_UPSTREAM_SRCS EXCLUDE REGEX "/src/draw/(dma2d|espressif|eve|nanovg|nema_gfx|nxp|opengles|renesas|sdl|sifli|vg_lite)/")
list(FILTER LVGL_UPSTREAM_SRCS EXCLUDE REGEX "/src/draw/sw/blend/(arm2d|helium|neon|riscv_v|sve2)/")

if(LVGL_SIM_RESOLVED_BACKEND STREQUAL "WIN32")
  # Replace upstream src/osal/lv_windows.c (which calls TerminateThread() in
  # lv_thread_delete() and can deadlock Windows process exit) with our graceful
  # WaitForSingleObject() implementation in src/lv_os_sim_win32.c.
  list(FILTER LVGL_UPSTREAM_SRCS EXCLUDE REGEX "/src/osal/lv_windows\\.c$")
  file(GLOB LVGL_BACKEND_SRCS CONFIGURE_DEPENDS
    "${LVGL_SRC_DIR}/drivers/windows/*.c")
else()
  file(GLOB LVGL_BACKEND_SRCS CONFIGURE_DEPENDS
    "${LVGL_SRC_DIR}/drivers/sdl/*.c")
endif()

set(LVGL_SIM_OWN_SRCS
  "${LVGL_MODULE_DIR}/native/src/lv_csharp_shim.c"
  "${CMAKE_CURRENT_SOURCE_DIR}/src/lv_sim_host.c")
if(LVGL_SIM_RESOLVED_BACKEND STREQUAL "WIN32")
  list(APPEND LVGL_SIM_OWN_SRCS
    "${CMAKE_CURRENT_SOURCE_DIR}/src/lv_os_sim_win32.c")
endif()

if(MSVC)
  set_source_files_properties(${LVGL_UPSTREAM_SRCS} ${LVGL_BACKEND_SRCS} PROPERTIES
    COMPILE_OPTIONS "/W0")
  set_source_files_properties(${LVGL_SIM_OWN_SRCS} PROPERTIES
    COMPILE_OPTIONS "/W4;/WX")
else()
  set_source_files_properties(${LVGL_UPSTREAM_SRCS} ${LVGL_BACKEND_SRCS} PROPERTIES
    COMPILE_OPTIONS "-Wno-error")
  set_source_files_properties(${LVGL_SIM_OWN_SRCS} PROPERTIES
    COMPILE_OPTIONS "-Wall;-Wextra;-Werror")
endif()

add_library(lvgl_dotnet_host SHARED
  ${LVGL_UPSTREAM_SRCS}
  ${LVGL_BACKEND_SRCS}
  ${LVGL_SIM_OWN_SRCS})

set_target_properties(lvgl_dotnet_host PROPERTIES
  WINDOWS_EXPORT_ALL_SYMBOLS ON
  OUTPUT_NAME "lvgl_dotnet_host")
if(WIN32)
  set_target_properties(lvgl_dotnet_host PROPERTIES PREFIX "")
endif()

target_compile_definitions(lvgl_dotnet_host PRIVATE
  "LV_CONF_PATH=<lvgl_sim/lv_conf.h>"
  LV_KCONFIG_IGNORE)

if(LVGL_SIM_RESOLVED_BACKEND STREQUAL "WIN32")
  target_compile_definitions(lvgl_dotnet_host PRIVATE LVGL_SIM_BACKEND_WIN32=1)
  target_link_libraries(lvgl_dotnet_host PRIVATE user32 gdi32 imm32 ole32 oleaut32 uuid)
else()
  target_compile_definitions(lvgl_dotnet_host PRIVATE LVGL_SIM_BACKEND_SDL2=1)
  if(TARGET SDL2::SDL2)
    target_link_libraries(lvgl_dotnet_host PRIVATE SDL2::SDL2)
  else()
    target_include_directories(lvgl_dotnet_host PRIVATE ${SDL2_INCLUDE_DIRS})
    target_link_libraries(lvgl_dotnet_host PRIVATE ${SDL2_LIBRARIES})
  endif()
endif()

# Include order: simulator headers and shared C# shim header, plus upstream LVGL as SYSTEM.
target_include_directories(lvgl_dotnet_host PRIVATE
  "${CMAKE_CURRENT_SOURCE_DIR}/include"
  "${LVGL_MODULE_DIR}/native/include")
target_include_directories(lvgl_dotnet_host SYSTEM PRIVATE
  "${LVGL_UPSTREAM_DIR}"
  "${LVGL_UPSTREAM_DIR}/include")
