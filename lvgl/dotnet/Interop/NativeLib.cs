namespace NuttX.Lvgl.Interop;

internal static class NativeLib
{
#if NUTTX_HOST_TEST
    internal const string Name = "lvgl_dotnet_host";
#else
    internal const string Name = "*";
#endif
}
