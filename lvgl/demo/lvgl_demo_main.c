#include <nuttx/config.h>

#include <generated/typed/devices.h>
#include <lvgl/lv_typed_port.h>

#include <errno.h>
#include <inttypes.h>
#include <limits.h>
#include <signal.h>
#include <stdbool.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#if defined(CONFIG_OS_DISPLAY) && defined(OS_ALIAS_DISPLAY)

#if LV_FONT_MONTSERRAT_20
#  define DEMO_FONT_TITLE (&lv_font_montserrat_20)
#else
#  define DEMO_FONT_TITLE LV_FONT_DEFAULT
#endif

#if LV_FONT_MONTSERRAT_16
#  define DEMO_FONT_BODY  (&lv_font_montserrat_16)
#else
#  define DEMO_FONT_BODY  LV_FONT_DEFAULT
#endif

#if LV_FONT_MONTSERRAT_14
#  define DEMO_FONT_SMALL (&lv_font_montserrat_14)
#else
#  define DEMO_FONT_SMALL LV_FONT_DEFAULT
#endif

typedef struct demo_state
{
  lv_typed_context *ctx;
  lv_obj_t         *info_label;
  lv_obj_t         *btn_label;
  lv_obj_t         *bl_label;
  lv_obj_t         *touch_label;
  lv_obj_t         *touch_led;
  lv_obj_t         *arc;
  uint32_t          click_count;
  bool              exit_requested;
} demo_state;

static const char *pixel_fmt_name(os_pixel_format fmt)
{
  switch (fmt)
    {
      case OS_PIXEL_FMT_RGB565:   return "RGB565";
      case OS_PIXEL_FMT_XRGB8888: return "XRGB8888";
      case OS_PIXEL_FMT_RGB888:   return "RGB888";
      default:                    return "UNKNOWN";
    }
}

static void on_count_btn_clicked(lv_event_t *e)
{
  demo_state *st = (demo_state *)lv_event_get_user_data(e);
  char buf[32];

  if (st == NULL)
    {
      return;
    }

  st->click_count++;
  snprintf(buf, sizeof(buf), "Tap Count: %" PRIu32, st->click_count);
  lv_label_set_text(st->btn_label, buf);
}

static void on_brightness_changed(lv_event_t *e)
{
  demo_state *st = (demo_state *)lv_event_get_user_data(e);
  lv_obj_t *slider = lv_event_get_target_obj(e);
  int32_t pct;
  char buf[32];

  if (st == NULL || slider == NULL)
    {
      return;
    }

  pct = lv_slider_get_value(slider);
  if (pct < 10)
    {
      pct = 10;
    }
  else if (pct > 100)
    {
      pct = 100;
    }

  (void)os_display_set_brightness(lv_typed_get_os_display(st->ctx),
                                  (uint32_t)pct * UINT32_C(10000));

  snprintf(buf, sizeof(buf), "Backlight: %" PRId32 "%%", pct);
  lv_label_set_text(st->bl_label, buf);
}

static void on_exit_btn_clicked(lv_event_t *e)
{
  demo_state *st = (demo_state *)lv_event_get_user_data(e);

  if (st != NULL)
    {
      st->exit_requested = true;
    }
}

static void arc_angle_exec_cb(void *obj, int32_t v)
{
  lv_arc_set_rotation((lv_obj_t *)obj, (uint32_t)v);
}

static void build_demo_ui(demo_state *st)
{
  lv_obj_t *scr = lv_screen_active();
  lv_obj_t *header;
  lv_obj_t *title;
  lv_obj_t *body;
  lv_obj_t *left_card;
  lv_obj_t *right_card;
  lv_obj_t *arc_label;
  lv_obj_t *count_btn;
  lv_obj_t *slider;
  lv_obj_t *footer;
  lv_obj_t *touch_row;
  lv_obj_t *exit_btn;
  lv_obj_t *exit_label;
  lv_anim_t anim;

  lv_obj_set_style_bg_color(scr, lv_color_hex(0x0F172A), 0);
  lv_obj_set_style_bg_opa(scr, LV_OPA_COVER, 0);
  lv_obj_set_style_pad_all(scr, 16, 0);
  lv_obj_set_style_pad_row(scr, 12, 0);
  lv_obj_set_flex_flow(scr, LV_FLEX_FLOW_COLUMN);

  /* Header */
  header = lv_obj_create(scr);
  lv_obj_set_width(header, LV_PCT(100));
  lv_obj_set_height(header, LV_SIZE_CONTENT);
  lv_obj_set_style_bg_color(header, lv_color_hex(0x1E293B), 0);
  lv_obj_set_style_border_width(header, 0, 0);
  lv_obj_set_style_radius(header, 12, 0);
  lv_obj_set_style_pad_all(header, 12, 0);
  lv_obj_set_flex_flow(header, LV_FLEX_FLOW_COLUMN);
  lv_obj_set_style_pad_row(header, 4, 0);

  title = lv_label_create(header);
  lv_label_set_text(title, "NuttX Typed Driver Framework + LVGL v9.6.1");
  lv_obj_set_style_text_font(title, DEMO_FONT_TITLE, 0);
  lv_obj_set_style_text_color(title, lv_color_hex(0xF8FAFC), 0);

  st->info_label = lv_label_create(header);
  lv_obj_set_style_text_font(st->info_label, DEMO_FONT_SMALL, 0);
  lv_obj_set_style_text_color(st->info_label, lv_color_hex(0x94A3B8), 0);
  lv_label_set_text(st->info_label, "Initializing...");

  /* Main content row */
  body = lv_obj_create(scr);
  lv_obj_set_width(body, LV_PCT(100));
  lv_obj_set_flex_grow(body, 1);
  lv_obj_set_style_bg_opa(body, LV_OPA_TRANSP, 0);
  lv_obj_set_style_border_width(body, 0, 0);
  lv_obj_set_style_pad_all(body, 0, 0);
  lv_obj_set_style_pad_column(body, 14, 0);
  lv_obj_set_flex_flow(body, LV_FLEX_FLOW_ROW);

  /* Left card: animated rotating arc */
  left_card = lv_obj_create(body);
  lv_obj_set_height(left_card, LV_PCT(100));
  lv_obj_set_flex_grow(left_card, 1);
  lv_obj_set_style_bg_color(left_card, lv_color_hex(0x1E293B), 0);
  lv_obj_set_style_border_width(left_card, 0, 0);
  lv_obj_set_style_radius(left_card, 12, 0);
  lv_obj_set_flex_flow(left_card, LV_FLEX_FLOW_COLUMN);
  lv_obj_set_flex_align(left_card, LV_FLEX_ALIGN_CENTER,
                        LV_FLEX_ALIGN_CENTER, LV_FLEX_ALIGN_CENTER);
  lv_obj_set_style_pad_row(left_card, 10, 0);

  st->arc = lv_arc_create(left_card);
  lv_obj_set_size(st->arc, 150, 150);
  lv_arc_set_bg_angles(st->arc, 0, 360);
  lv_arc_set_angles(st->arc, 0, 110);
  lv_obj_remove_style(st->arc, NULL, LV_PART_KNOB);
  lv_obj_set_clickable(st->arc, false);
  lv_obj_set_style_arc_width(st->arc, 14, LV_PART_MAIN);
  lv_obj_set_style_arc_width(st->arc, 14, LV_PART_INDICATOR);
  lv_obj_set_style_arc_color(st->arc, lv_color_hex(0x334155), LV_PART_MAIN);
  lv_obj_set_style_arc_color(st->arc, lv_color_hex(0x38BDF8), LV_PART_INDICATOR);

  lv_anim_init(&anim);
  lv_anim_set_var(&anim, st->arc);
  lv_anim_set_exec_cb(&anim, arc_angle_exec_cb);
  lv_anim_set_values(&anim, 0, 360);
  lv_anim_set_duration(&anim, 1800);
  lv_anim_set_repeat_count(&anim, LV_ANIM_REPEAT_INFINITE);
  lv_anim_start(&anim);

  arc_label = lv_label_create(left_card);
  lv_label_set_text(arc_label, "VSync Double-Buffer");
  lv_obj_set_style_text_font(arc_label, DEMO_FONT_BODY, 0);
  lv_obj_set_style_text_color(arc_label, lv_color_hex(0xCBD5E1), 0);

  /* Right card: interactive controls */
  right_card = lv_obj_create(body);
  lv_obj_set_height(right_card, LV_PCT(100));
  lv_obj_set_flex_grow(right_card, 1);
  lv_obj_set_style_bg_color(right_card, lv_color_hex(0x1E293B), 0);
  lv_obj_set_style_border_width(right_card, 0, 0);
  lv_obj_set_style_radius(right_card, 12, 0);
  lv_obj_set_style_pad_all(right_card, 18, 0);
  lv_obj_set_style_pad_row(right_card, 18, 0);
  lv_obj_set_flex_flow(right_card, LV_FLEX_FLOW_COLUMN);
  lv_obj_set_flex_align(right_card, LV_FLEX_ALIGN_CENTER,
                        LV_FLEX_ALIGN_CENTER, LV_FLEX_ALIGN_CENTER);

  count_btn = lv_button_create(right_card);
  lv_obj_set_width(count_btn, LV_PCT(85));
  lv_obj_set_height(count_btn, 52);
  lv_obj_set_style_bg_color(count_btn, lv_color_hex(0x0284C7), 0);
  lv_obj_set_style_radius(count_btn, 10, 0);
  lv_obj_add_event_cb(count_btn, on_count_btn_clicked, LV_EVENT_CLICKED, st);

  st->btn_label = lv_label_create(count_btn);
  lv_label_set_text(st->btn_label, "Tap Count: 0");
  lv_obj_set_style_text_font(st->btn_label, DEMO_FONT_BODY, 0);
  lv_obj_center(st->btn_label);

  st->bl_label = lv_label_create(right_card);
  lv_label_set_text(st->bl_label, "Backlight: 80%");
  lv_obj_set_style_text_font(st->bl_label, DEMO_FONT_BODY, 0);
  lv_obj_set_style_text_color(st->bl_label, lv_color_hex(0xE2E8F0), 0);

  slider = lv_slider_create(right_card);
  lv_obj_set_width(slider, LV_PCT(85));
  lv_slider_set_range(slider, 10, 100);
  lv_slider_set_value(slider, 80, LV_ANIM_OFF);
  lv_obj_add_event_cb(slider, on_brightness_changed, LV_EVENT_VALUE_CHANGED, st);

  /* Footer: touch status + Exit button */
  footer = lv_obj_create(scr);
  lv_obj_set_width(footer, LV_PCT(100));
  lv_obj_set_height(footer, LV_SIZE_CONTENT);
  lv_obj_set_style_bg_color(footer, lv_color_hex(0x1E293B), 0);
  lv_obj_set_style_border_width(footer, 0, 0);
  lv_obj_set_style_radius(footer, 12, 0);
  lv_obj_set_style_pad_all(footer, 10, 0);
  lv_obj_set_flex_flow(footer, LV_FLEX_FLOW_ROW);
  lv_obj_set_flex_align(footer, LV_FLEX_ALIGN_SPACE_BETWEEN,
                        LV_FLEX_ALIGN_CENTER, LV_FLEX_ALIGN_CENTER);

  touch_row = lv_obj_create(footer);
  lv_obj_set_size(touch_row, LV_SIZE_CONTENT, LV_SIZE_CONTENT);
  lv_obj_set_style_bg_opa(touch_row, LV_OPA_TRANSP, 0);
  lv_obj_set_style_border_width(touch_row, 0, 0);
  lv_obj_set_style_pad_all(touch_row, 0, 0);
  lv_obj_set_style_pad_column(touch_row, 10, 0);
  lv_obj_set_flex_flow(touch_row, LV_FLEX_FLOW_ROW);
  lv_obj_set_flex_align(touch_row, LV_FLEX_ALIGN_START,
                        LV_FLEX_ALIGN_CENTER, LV_FLEX_ALIGN_CENTER);

  st->touch_led = lv_led_create(touch_row);
  lv_obj_set_size(st->touch_led, 16, 16);
  lv_led_set_color(st->touch_led,
                   lv_typed_has_touch(st->ctx)
                     ? lv_color_hex(0x22C55E)
                     : lv_color_hex(0xF59E0B));
  lv_led_on(st->touch_led);

  st->touch_label = lv_label_create(touch_row);
  lv_obj_set_style_text_font(st->touch_label, DEMO_FONT_SMALL, 0);
  lv_obj_set_style_text_color(st->touch_label, lv_color_hex(0xCBD5E1), 0);
  lv_label_set_text(st->touch_label,
                    lv_typed_has_touch(st->ctx)
                      ? "Touch: Ready"
                      : "Touch: Not Available");

  exit_btn = lv_button_create(footer);
  lv_obj_set_size(exit_btn, 110, 40);
  lv_obj_set_style_bg_color(exit_btn, lv_color_hex(0xDC2626), 0);
  lv_obj_set_style_radius(exit_btn, 8, 0);
  lv_obj_add_event_cb(exit_btn, on_exit_btn_clicked, LV_EVENT_CLICKED, st);

  exit_label = lv_label_create(exit_btn);
  lv_label_set_text(exit_label, "Exit");
  lv_obj_set_style_text_font(exit_label, DEMO_FONT_BODY, 0);
  lv_obj_center(exit_label);
}

static void update_status_labels(demo_state *st, uint32_t elapsed_sec)
{
  char buf[96];
  lv_indev_t *indev;

  snprintf(buf, sizeof(buf),
           "%ux%u %s | Uptime: %" PRIu32 "s | Frames: %" PRIu64,
           (unsigned int)lv_typed_get_width(st->ctx),
           (unsigned int)lv_typed_get_height(st->ctx),
           pixel_fmt_name(lv_typed_get_pixel_format(st->ctx)),
           elapsed_sec,
           lv_typed_get_frame_count(st->ctx));
  lv_label_set_text(st->info_label, buf);

  indev = lv_typed_get_touch_indev(st->ctx);
  if (indev != NULL)
    {
      if (lv_indev_get_state(indev) == LV_INDEV_STATE_PRESSED)
        {
          lv_point_t pt;

          lv_indev_get_point(indev, &pt);
          snprintf(buf, sizeof(buf), "Touch: DOWN (%" PRId32 ", %" PRId32 ")",
                   pt.x, pt.y);
          lv_label_set_text(st->touch_label, buf);
          lv_led_set_brightness(st->touch_led, LV_LED_BRIGHT_MAX);
        }
      else
        {
          lv_label_set_text(st->touch_label, "Touch: Ready");
          lv_led_set_brightness(st->touch_led, 140u);
        }
    }
}

static volatile sig_atomic_t g_stop_req = 0;

static void on_stop_signal(int sig)
{
  (void)sig;
  g_stop_req = 1;
}

static bool parse_u32_arg(const char *s, uint32_t *out_val)
{
  char *endptr = NULL;
  unsigned long val;

  if (s == NULL || s[0] < '0' || s[0] > '9')
    {
      return false;
    }

  errno = 0;
  val = strtoul(s, &endptr, 10);
  if (errno == ERANGE || endptr == s || *endptr != '\0' || val > UINT32_MAX)
    {
      return false;
    }

  *out_val = (uint32_t)val;
  return true;
}

static void print_usage(void)
{
  printf("Usage: lvgl_demo [-t <seconds>]\n");
  printf("  -t <seconds>  Auto-exit after N seconds (default: run until Exit button)\n");
}

int main(int argc, char *argv[])
{
  uint32_t duration_sec = 0u;
  lv_typed_config cfg;
  lv_typed_context *ctx = NULL;
  demo_state *st;
  os_result res;
  uint64_t start_ns;
  uint64_t last_ui_update_ns = 0u;
  int i;

  for (i = 1; i < argc; i++)
    {
      if (strcmp(argv[i], "-h") == 0 || strcmp(argv[i], "--help") == 0)
        {
          print_usage();
          return EXIT_SUCCESS;
        }
      else if (strcmp(argv[i], "-t") == 0)
        {
          if ((i + 1) >= argc)
            {
              printf("lvgl_demo: missing value for -t\n");
              print_usage();
              return EXIT_FAILURE;
            }
          if (!parse_u32_arg(argv[++i], &duration_sec))
            {
              printf("lvgl_demo: invalid -t value '%s'\n", argv[i]);
              print_usage();
              return EXIT_FAILURE;
            }
        }
      else
        {
          printf("lvgl_demo: unknown argument '%s'\n", argv[i]);
          print_usage();
          return EXIT_FAILURE;
        }
    }

  memset(&cfg, 0, sizeof(cfg));
  cfg.display_alias                 = OS_ALIAS_DISPLAY;
#ifdef OS_ALIAS_TOUCH
  cfg.touch_alias                   = OS_ALIAS_TOUCH;
#endif
  cfg.brightness_ppm                = UINT32_C(800000);
  cfg.present_timeout_ms            = 500u;
  cfg.enable_auto_external_dma_heap = true;

  g_stop_req = 0;
  (void)signal(SIGINT, on_stop_signal);
  (void)signal(SIGTERM, on_stop_signal);

  res = lv_typed_init(&cfg, &ctx);
  if (res.code != OS_OK)
    {
      (void)signal(SIGINT, SIG_DFL);
      (void)signal(SIGTERM, SIG_DFL);
      printf("[FAIL] lv_typed_init failed (code=%u, domain=%u)\n",
             (unsigned int)res.code, (unsigned int)res.domain);
      return EXIT_FAILURE;
    }

  st = (demo_state *)calloc(1u, sizeof(*st));
  if (st == NULL)
    {
      lv_typed_deinit(ctx);
      (void)signal(SIGINT, SIG_DFL);
      (void)signal(SIGTERM, SIG_DFL);
      printf("[FAIL] out of memory\n");
      return EXIT_FAILURE;
    }

  st->ctx = ctx;
  build_demo_ui(st);

  printf("[INFO] lvgl_demo started (%ux%u %s, touch=%s",
         (unsigned int)lv_typed_get_width(ctx),
         (unsigned int)lv_typed_get_height(ctx),
         pixel_fmt_name(lv_typed_get_pixel_format(ctx)),
         lv_typed_has_touch(ctx) ? "enabled" : "none");
  if (duration_sec > 0u)
    {
      printf(", timeout=%" PRIu32 "s", duration_sec);
    }
  printf(")\n");

  start_ns = os_typed_now_ns();
  while (!st->exit_requested && g_stop_req == 0)
    {
      uint64_t now_ns = os_typed_now_ns();
      uint32_t elapsed_sec = (uint32_t)((now_ns - start_ns) / UINT64_C(1000000000));
      uint32_t wait_ms;

      if (duration_sec > 0u && elapsed_sec >= duration_sec)
        {
          break;
        }

      if (last_ui_update_ns == 0u ||
          (now_ns - last_ui_update_ns) >= UINT64_C(250000000))
        {
          update_status_labels(st, elapsed_sec);
          last_ui_update_ns = now_ns;
        }

      wait_ms = lv_timer_handler();
      if (wait_ms < 5u)
        {
          wait_ms = 5u;
        }
      else if (wait_ms > 20u)
        {
          wait_ms = 20u;
        }

      os_typed_sleep_us(wait_ms * 1000u);
    }

  printf("[PASS] lvgl_demo exited (frames=%" PRIu64 ", clicks=%" PRIu32 ")\n",
         lv_typed_get_frame_count(ctx), st->click_count);

  lv_typed_deinit(ctx);
  free(st);
  (void)signal(SIGINT, SIG_DFL);
  (void)signal(SIGTERM, SIG_DFL);
  return EXIT_SUCCESS;
}

#else /* !CONFIG_OS_DISPLAY || !OS_ALIAS_DISPLAY */

int main(int argc, char *argv[])
{
  (void)argc;
  (void)argv;
  printf("lvgl_demo: CONFIG_OS_DISPLAY or OS_ALIAS_DISPLAY is not enabled on this board.\n");
  return EXIT_FAILURE;
}

#endif
