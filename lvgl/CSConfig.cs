using CSConfig.Runtime;

namespace Lvgl.ConfigDescriptions;

internal sealed class LvglMenu : Menu
{
    public Config<bool> Lvgl { get; private set; } = null!;
    public Config<bool> LvglDemo { get; private set; } = null!;
    public Config<int> LvglMemSizeKb { get; private set; } = null!;
    public Config<bool> LvglFont14 { get; private set; } = null!;
    public Config<bool> LvglFont16 { get; private set; } = null!;
    public Config<bool> LvglFont20 { get; private set; } = null!;
    public Config<bool> LvglFont24 { get; private set; } = null!;
    public Config<bool> LvglPerfMonitor { get; private set; } = null!;
    public Config<int> LvglLogLevel { get; private set; } = null!;
    public Config<bool> LvglUserConf { get; private set; } = null!;

    internal LvglMenu()
    {
        if (Symbols.TypedDriverFramework.Value && Symbols.OsDisplay.Value)
        {
            Lvgl = this.Config<bool>("LVGL")
                .Prompt("LVGL v9.6.1 graphics library (typed driver framework)")
                .Default(false)
                .Help("Enables the out-of-tree LVGL v9.6.1 service module and its pure-C chip-agnostic typed display/input port.");

            if (Lvgl.Value)
            {
                LvglDemo = this.Config<bool>("LVGL_DEMO")
                    .Prompt("LVGL interactive NSH demo (lvgl_demo)")
                    .Default(false)
                    .Help("Registers the lvgl_demo NSH built-in command exercising typed display, backlight, and optional touch input.");

                LvglMemSizeKb = this.Config<int>("LVGL_MEM_SIZE_KB")
                    .Prompt("LVGL built-in TLSF heap size (KiB)")
                    .Default(128)
                    .Range(static () => RuleValue.From("32"), static () => RuleValue.From("4096"))
                    .Help("Size in KiB of the built-in TLSF memory pool used by LVGL (LV_MEM_SIZE).");

                LvglFont14 = this.Config<bool>("LVGL_FONT_14")
                    .Prompt("Built-in Montserrat 14pt font")
                    .Default(true)
                    .Help("Enables LV_FONT_MONTSERRAT_14 in LVGL.");

                LvglFont16 = this.Config<bool>("LVGL_FONT_16")
                    .Prompt("Built-in Montserrat 16pt font")
                    .Default(true)
                    .Help("Enables LV_FONT_MONTSERRAT_16 in LVGL.");

                LvglFont20 = this.Config<bool>("LVGL_FONT_20")
                    .Prompt("Built-in Montserrat 20pt font")
                    .Default(true)
                    .Help("Enables LV_FONT_MONTSERRAT_20 in LVGL.");

                LvglFont24 = this.Config<bool>("LVGL_FONT_24")
                    .Prompt("Built-in Montserrat 24pt font")
                    .Default(true)
                    .Help("Enables LV_FONT_MONTSERRAT_24 in LVGL.");

                LvglPerfMonitor = this.Config<bool>("LVGL_PERF_MONITOR")
                    .Prompt("On-screen FPS/CPU performance monitor")
                    .Default(false)
                    .Help("Enables LV_USE_SYSMON and LV_USE_PERF_MONITOR to render live FPS and CPU usage in the screen corner.");

                LvglLogLevel = this.Config<int>("LVGL_LOG_LEVEL")
                    .Prompt("LVGL log verbosity (0=Off, 1=Error, 2=Warn, 3=Info)")
                    .Default(2)
                    .Range(static () => RuleValue.From("0"), static () => RuleValue.From("3"))
                    .Help("Controls LV_USE_LOG and LV_LOG_LEVEL: 0=Off, 1=Error, 2=Warn, 3=Info.");

                LvglUserConf = this.Config<bool>("LVGL_USER_CONF")
                    .Prompt("Include custom <lv_conf_user.h> override")
                    .Default(false)
                    .Help("Advanced escape hatch: includes <lv_conf_user.h> at the top of lv_conf.h so custom overrides take precedence without macro redefinition warnings.");
            }
        }
    }
}
