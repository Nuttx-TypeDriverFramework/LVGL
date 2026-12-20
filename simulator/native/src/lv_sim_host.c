#include <lvgl_sim/lv_sim_host.h>

#include <stddef.h>
#include <stdint.h>
#include <stdlib.h>
#include <string.h>

#if LV_USE_WINDOWS
#  ifndef WIN32_LEAN_AND_MEAN
#    define WIN32_LEAN_AND_MEAN
#  endif
#  include <windows.h>
#  include <lvgl/drivers/windows/lv_windows_display.h>
#  include <lvgl/drivers/windows/lv_windows_input.h>
#  include <src/misc/lv_timer_private.h>
#elif LV_USE_SDL
#  include <lvgl/drivers/sdl/lv_sdl_window.h>
#  include <lvgl/drivers/sdl/lv_sdl_mouse.h>
#  include <lvgl/drivers/sdl/lv_sdl_mousewheel.h>
#  include <lvgl/drivers/sdl/lv_sdl_keyboard.h>
#endif

/*============================================================================
 * Simulator Host State & Limits
 *============================================================================*/

#define LV_SIM_MAX_DIMENSION 16384

typedef struct lv_sim_state
{
  bool          initialized;
  bool          is_open;
  bool          is_headless;
  lv_display_t *disp;
  uint8_t      *headless_buf;
  size_t        headless_buf_size;
#if LV_USE_WINDOWS
  HANDLE        win_thread;
#endif
} lv_sim_state;

static lv_sim_state g_sim;

static void sim_display_delete_cb(lv_event_t *e)
{
  (void)e;
  g_sim.disp    = NULL;
  g_sim.is_open = false;
}

static void sim_headless_flush_cb(lv_display_t    *disp,
                                  const lv_area_t *area,
                                  uint8_t         *px_map)
{
  (void)area;
  (void)px_map;
  lv_display_flush_ready(disp);
}

#if LV_USE_WINDOWS
static void sim_disarm_windows_exit_timer(void)
{
  /* Upstream lv_windows_platform_init() creates a 200ms timer with
   * user_data == NULL that calls exit(0) whenever no display exists.
   * Delete it right after lv_init() so headless/window shutdown never
   * terminates the host process unexpectedly.
   */
  lv_timer_t *timer = lv_timer_get_next(NULL);
  while (timer != NULL)
    {
      lv_timer_t *next = lv_timer_get_next(timer);
      if (timer->period == 200u && timer->user_data == NULL)
        {
          lv_timer_delete(timer);
        }
      timer = next;
    }
}

static void sim_utf8_to_wide_truncated(const char *utf8,
                                       wchar_t    *dst,
                                       size_t      dst_cap)
{
  int needed;

  if (dst_cap == 0u)
    {
      return;
    }

  if (utf8 == NULL || utf8[0] == '\0')
    {
      utf8 = "NuttX LVGL Simulator";
    }

  needed = MultiByteToWideChar(CP_UTF8, 0, utf8, -1, NULL, 0);
  if (needed > 0 && (size_t)needed <= dst_cap)
    {
      if (MultiByteToWideChar(CP_UTF8, 0, utf8, -1, dst, (int)dst_cap) > 0)
        {
          return;
        }
    }
  else if (needed > 0)
    {
      wchar_t *tmp = (wchar_t *)malloc((size_t)needed * sizeof(wchar_t));
      if (tmp != NULL)
        {
          int written = MultiByteToWideChar(CP_UTF8, 0, utf8, -1, tmp, needed);
          if (written > 0)
            {
              size_t copy_len = dst_cap - 1u;
              memcpy(dst, tmp, copy_len * sizeof(wchar_t));
              dst[copy_len] = L'\0';
              free(tmp);
              return;
            }
          free(tmp);
        }
    }

  {
    static const wchar_t k_fallback[] = L"NuttX LVGL Simulator";
    size_t fallback_len = (sizeof(k_fallback) / sizeof(k_fallback[0])) - 1u;
    size_t copy_len = fallback_len < (dst_cap - 1u) ? fallback_len : (dst_cap - 1u);
    memcpy(dst, k_fallback, copy_len * sizeof(wchar_t));
    dst[copy_len] = L'\0';
  }
}
#endif

static bool sim_validate_dimensions(int32_t width, int32_t height)
{
  uint64_t pixels;

  if (width <= 0 || height <= 0 ||
      width > LV_SIM_MAX_DIMENSION || height > LV_SIM_MAX_DIMENSION)
    {
      return false;
    }

  pixels = (uint64_t)width * (uint64_t)height;
  return pixels <= ((uint64_t)UINT32_MAX / 4u);
}

/*============================================================================
 * Simulator Lifecycle & Event API
 *============================================================================*/

int32_t lv_cs_sim_init_window(int32_t width, int32_t height, const char *title)
{
  lv_display_t *disp = NULL;
#if LV_USE_WINDOWS
  HANDLE win_thread = NULL;
#endif

  if (g_sim.initialized)
    {
      return -16; /* EBUSY */
    }

  if (!sim_validate_dimensions(width, height))
    {
      return -22; /* EINVAL */
    }

  lv_init();

#if LV_USE_WINDOWS
  sim_disarm_windows_exit_timer();

  {
    wchar_t wtitle[256];
    sim_utf8_to_wide_truncated(title, wtitle, 256u);

    disp = lv_windows_create_display(
      wtitle,
      width,
      height,
      100,
      false,
      true);
    if (disp != NULL)
      {
        HWND hwnd;

        lv_lock();
        if (lv_display_get_next(NULL) != disp)
          {
            lv_unlock();
            disp = NULL;
          }
        else
          {
            hwnd = lv_windows_get_display_window_handle(disp);
            if (hwnd != NULL)
              {
                DWORD tid = GetWindowThreadProcessId(hwnd, NULL);
                if (tid != 0u)
                  {
                    win_thread = OpenThread(SYNCHRONIZE, FALSE, tid);
                  }
              }

            (void)lv_windows_acquire_pointer_indev(disp);
            (void)lv_windows_acquire_keypad_indev(disp);
            lv_display_add_event_cb(disp, sim_display_delete_cb, LV_EVENT_DELETE, NULL);

            g_sim.initialized       = true;
            g_sim.is_open           = true;
            g_sim.is_headless       = false;
            g_sim.disp              = disp;
            g_sim.headless_buf      = NULL;
            g_sim.headless_buf_size = 0u;
            g_sim.win_thread        = win_thread;
            lv_unlock();
            return 0;
          }
      }
  }
#elif LV_USE_SDL
  {
    disp = lv_sdl_window_create(width, height);
    if (disp != NULL)
      {
        if (title != NULL && title[0] != '\0')
          {
            lv_sdl_window_set_title(disp, title);
          }

        (void)lv_sdl_mouse_create();
        (void)lv_sdl_mousewheel_create();
        (void)lv_sdl_keyboard_create();
        lv_display_add_event_cb(disp, sim_display_delete_cb, LV_EVENT_DELETE, NULL);

        g_sim.initialized       = true;
        g_sim.is_open           = true;
        g_sim.is_headless       = false;
        g_sim.disp              = disp;
        g_sim.headless_buf      = NULL;
        g_sim.headless_buf_size = 0u;
        return 0;
      }
  }
#else
  (void)title;
  disp = NULL;
#endif

#if LV_USE_SDL
  lv_sdl_quit();
#endif
  lv_deinit();
#if LV_USE_WINDOWS
  (void)UnregisterClassW(L"LVGL.Window", NULL);
#endif
  return -5; /* EIO */
}

int32_t lv_cs_sim_init_headless(int32_t width, int32_t height)
{
  size_t buf_size;
  uint8_t *buf;
  lv_display_t *disp;

  if (g_sim.initialized)
    {
      return -16; /* EBUSY */
    }

  if (!sim_validate_dimensions(width, height))
    {
      return -22; /* EINVAL */
    }

  buf_size = (size_t)((uint64_t)width * (uint64_t)height * 4u);
  buf      = (uint8_t *)calloc(1u, buf_size);
  if (buf == NULL)
    {
      return -12; /* ENOMEM */
    }

  lv_init();
#if LV_USE_WINDOWS
  sim_disarm_windows_exit_timer();
#endif
  lv_tick_set_cb(NULL);

  disp = lv_display_create(width, height);
  if (disp == NULL)
    {
      lv_deinit();
#if LV_USE_WINDOWS
      (void)UnregisterClassW(L"LVGL.Window", NULL);
#endif
      free(buf);
      return -12; /* ENOMEM */
    }

  lv_display_set_color_format(disp, LV_COLOR_FORMAT_XRGB8888);
  lv_display_set_flush_cb(disp, sim_headless_flush_cb);
  lv_display_set_buffers(disp,
                         buf,
                         NULL,
                         (uint32_t)buf_size,
                         LV_DISPLAY_RENDER_MODE_PARTIAL);
  lv_display_add_event_cb(disp, sim_display_delete_cb, LV_EVENT_DELETE, NULL);

  g_sim.initialized       = true;
  g_sim.is_open           = true;
  g_sim.is_headless       = true;
  g_sim.disp              = disp;
  g_sim.headless_buf      = buf;
  g_sim.headless_buf_size = buf_size;
#if LV_USE_WINDOWS
  g_sim.win_thread        = NULL;
#endif
  return 0;
}

uint32_t lv_cs_sim_step(void)
{
  uint32_t next_ms;

  if (!g_sim.initialized)
    {
      return 0u;
    }

  lv_lock();
  if (!g_sim.is_open)
    {
      lv_unlock();
      return 0u;
    }

  if (g_sim.is_headless)
    {
      lv_tick_inc(16u);
    }
  lv_unlock();

  /* lv_timer_handler() acquires lv_lock() internally under LV_USE_OS. */
  next_ms = lv_timer_handler();
  return next_ms;
}

bool lv_cs_sim_is_open(void)
{
  bool open;

  if (!g_sim.initialized)
    {
      return false;
    }

  lv_lock();
  open = g_sim.is_open && (g_sim.disp != NULL);
  lv_unlock();
  return open;
}

void lv_cs_sim_deinit(void)
{
  if (!g_sim.initialized)
    {
      return;
    }

#if LV_USE_WINDOWS
  {
    HWND hwnd = NULL;
    HANDLE win_thread = NULL;

    lv_lock();
    if (!g_sim.is_headless && g_sim.disp != NULL)
      {
        hwnd = lv_windows_get_display_window_handle(g_sim.disp);
      }
    win_thread       = g_sim.win_thread;
    g_sim.win_thread = NULL;
    lv_unlock();

    /* Never hold lv_lock() while posting WM_CLOSE or waiting for the GUI
     * thread: WM_DESTROY acquires lv_lock() to delete the display.
     */
    if (hwnd != NULL && IsWindow(hwnd))
      {
        (void)PostMessageW(hwnd, WM_CLOSE, 0, 0);
      }

    if (win_thread != NULL)
      {
        (void)WaitForSingleObject(win_thread, 3000u);
        CloseHandle(win_thread);
      }
  }
#endif

  if (g_sim.disp != NULL)
    {
      lv_display_delete(g_sim.disp);
      g_sim.disp = NULL;
    }

#if LV_USE_SDL
  if (!g_sim.is_headless)
    {
      lv_sdl_quit();
    }
#endif

  lv_deinit();

#if LV_USE_WINDOWS
  (void)UnregisterClassW(L"LVGL.Window", NULL);
#endif

  if (g_sim.headless_buf != NULL)
    {
      free(g_sim.headless_buf);
      g_sim.headless_buf = NULL;
    }

  g_sim.headless_buf_size = 0u;
  g_sim.is_open           = false;
  g_sim.is_headless       = false;
  g_sim.initialized       = false;
}

void lv_cs_sim_send_event(lv_obj_t *obj, uint32_t event_code)
{
  if (!g_sim.initialized || obj == NULL)
    {
      return;
    }

  lv_lock();
  (void)lv_obj_send_event(obj, (lv_event_code_t)event_code, NULL);
  lv_unlock();
}

void lv_cs_sim_lock(void)
{
  if (!g_sim.initialized)
    {
      return;
    }

  lv_lock();
}

void lv_cs_sim_unlock(void)
{
  if (!g_sim.initialized)
    {
      return;
    }

  lv_unlock();
}

/*============================================================================
 * Port API Equivalents for Cross-Platform C# Compatibility
 *============================================================================*/

int32_t lv_cs_port_init(const char *display_path,
                        const char *input_path)
{
  (void)input_path;
  return lv_cs_sim_init_window(800, 480, display_path);
}

void lv_cs_port_deinit(void)
{
  lv_cs_sim_deinit();
}

uint32_t lv_cs_port_timer_handler(void)
{
  if (!g_sim.initialized)
    {
      return 0u;
    }

  /* lv_timer_handler() acquires lv_lock() internally under LV_USE_OS. */
  return lv_timer_handler();
}

void lv_cs_port_tick_inc(uint32_t ms)
{
  if (!g_sim.initialized)
    {
      return;
    }

  lv_lock();
  lv_tick_inc(ms);
  lv_unlock();
}
