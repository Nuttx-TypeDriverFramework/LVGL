using NuttX.Lvgl.Interop;

namespace NuttX.Lvgl;

public static unsafe class LvPort
{
    public static int Init(string? displayPath = "/dev/display0", string? inputPath = null) =>
        Utf8StringHelper.InvokeWithTwoOptionalUtf8(displayPath, inputPath, &LvNative.PortInit);

    public static void Deinit() => LvNative.PortDeinit();

    public static uint TimerHandler() => LvNative.PortTimerHandler();

    public static void TickInc(uint ms) => LvNative.PortTickInc(ms);

    public static LvScreen ActiveScreen() => new(new LvObj(LvNative.ScreenActive()));

    public static void LoadScreen(LvScreen screen) => LvNative.ScreenLoad(screen.Obj.Handle);

    public static void LoadScreen(LvObj screen) => LvNative.ScreenLoad(screen.Handle);
}
