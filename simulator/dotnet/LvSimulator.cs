using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace NuttX.Lvgl.Simulator;

internal static unsafe class LvSimNative
{
    private const string LibName = "lvgl_dotnet_host";

    [DllImport(LibName, EntryPoint = "lv_cs_sim_init_window", CallingConvention = CallingConvention.Cdecl)]
    internal static extern int InitWindow(int width, int height, byte* title);

    [DllImport(LibName, EntryPoint = "lv_cs_sim_init_headless", CallingConvention = CallingConvention.Cdecl)]
    internal static extern int InitHeadless(int width, int height);

    [DllImport(LibName, EntryPoint = "lv_cs_sim_step", CallingConvention = CallingConvention.Cdecl)]
    internal static extern uint Step();

    [DllImport(LibName, EntryPoint = "lv_cs_sim_is_open", CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    internal static extern bool IsOpen();

    [DllImport(LibName, EntryPoint = "lv_cs_sim_deinit", CallingConvention = CallingConvention.Cdecl)]
    internal static extern void Deinit();

    [DllImport(LibName, EntryPoint = "lv_cs_sim_send_event", CallingConvention = CallingConvention.Cdecl)]
    internal static extern void SendEvent(nint obj, uint eventCode);

    [DllImport(LibName, EntryPoint = "lv_cs_sim_lock", CallingConvention = CallingConvention.Cdecl)]
    internal static extern void Lock();

    [DllImport(LibName, EntryPoint = "lv_cs_sim_unlock", CallingConvention = CallingConvention.Cdecl)]
    internal static extern void Unlock();
}

public static unsafe class LvSimulator
{
    private const string NativeLibraryBaseName = "lvgl_dotnet_host";
    private static readonly Lock s_resolverLock = new();
    private static int s_resolverInstalled;
    private static nint s_nativeHandle;

    public static bool IsOpen
    {
        get
        {
            EnsureResolverInstalled();
            return LvSimNative.IsOpen();
        }
    }

    public static void EnsureResolverInstalled()
    {
        if (Volatile.Read(ref s_resolverInstalled) != 0)
        {
            return;
        }

        lock (s_resolverLock)
        {
            if (Volatile.Read(ref s_resolverInstalled) != 0)
            {
                return;
            }

            NativeLibrary.SetDllImportResolver(typeof(LvPort).Assembly, ResolveNativeLibrary);
            NativeLibrary.SetDllImportResolver(typeof(LvSimulator).Assembly, ResolveNativeLibrary);
            Volatile.Write(ref s_resolverInstalled, 1);
        }
    }

    public static void Run(int width, int height, string? title, Action<LvScreen> setup)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        ArgumentNullException.ThrowIfNull(setup);

        EnsureResolverInstalled();

        int rc = InitWindowWithUtf8Title(width, height, title);
        if (rc != 0)
        {
            throw new InvalidOperationException($"lv_cs_sim_init_window({width}, {height}) failed with error code {rc}.");
        }

        try
        {
            LvSimNative.Lock();
            try
            {
                if (LvSimNative.IsOpen())
                {
                    LvScreen activeScreen = LvPort.ActiveScreen();
                    setup(activeScreen);
                }
            }
            finally
            {
                LvSimNative.Unlock();
            }

            while (LvSimNative.IsOpen())
            {
                uint suggestedWaitMs = LvSimNative.Step();
                int sleepMs = (int)Math.Clamp(suggestedWaitMs, 1u, 16u);
                Thread.Sleep(sleepMs);
            }
        }
        finally
        {
            LvSimNative.Deinit();
        }
    }

    public static void InitializeHeadless(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        EnsureResolverInstalled();

        int rc = LvSimNative.InitHeadless(width, height);
        if (rc != 0)
        {
            throw new InvalidOperationException($"lv_cs_sim_init_headless({width}, {height}) failed with error code {rc}.");
        }
    }

    public static uint Step()
    {
        EnsureResolverInstalled();
        return LvSimNative.Step();
    }

    public static void SendEvent(LvObj obj, LvEventCode code)
    {
        EnsureResolverInstalled();
        LvSimNative.SendEvent(obj.Handle, (uint)code);
    }

    public static void Shutdown()
    {
        EnsureResolverInstalled();
        LvSimNative.Deinit();
    }

    private static int InitWindowWithUtf8Title(int width, int height, string? title)
    {
        if (string.IsNullOrEmpty(title))
        {
            return LvSimNative.InitWindow(width, height, null);
        }

        int byteCount = Encoding.UTF8.GetByteCount(title);
        byte[] buffer = new byte[byteCount + 1];
        Encoding.UTF8.GetBytes(title, buffer);
        buffer[byteCount] = 0;

        fixed (byte* ptr = buffer)
        {
            return LvSimNative.InitWindow(width, height, ptr);
        }
    }

    private static nint CacheOrFreeLoadedHandle(nint loaded)
    {
        nint existing = Interlocked.CompareExchange(ref s_nativeHandle, loaded, 0);
        if (existing != 0)
        {
            NativeLibrary.Free(loaded);
            return existing;
        }

        return loaded;
    }

    private static nint ResolveNativeLibrary(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
    {
        if (libraryName != "*" && !string.Equals(libraryName, NativeLibraryBaseName, StringComparison.OrdinalIgnoreCase))
        {
            return 0;
        }

        nint cached = Volatile.Read(ref s_nativeHandle);
        if (cached != 0)
        {
            return cached;
        }

        string fileName = OperatingSystem.IsWindows()
            ? NativeLibraryBaseName + ".dll"
            : OperatingSystem.IsMacOS()
                ? "lib" + NativeLibraryBaseName + ".dylib"
                : "lib" + NativeLibraryBaseName + ".so";

        string baseDir = AppContext.BaseDirectory;
        List<string> candidates =
        [
            Path.Combine(baseDir, fileName),
            Path.Combine(baseDir, "runtimes", RuntimeInformation.RuntimeIdentifier, "native", fileName),
        ];

        if (OperatingSystem.IsWindows())
        {
            candidates.Add(Path.Combine(baseDir, "runtimes", "win-x64", "native", fileName));
        }

        foreach (string candidate in candidates)
        {
            if (File.Exists(candidate) && NativeLibrary.TryLoad(candidate, out nint loaded))
            {
                return CacheOrFreeLoadedHandle(loaded);
            }
        }

        if (NativeLibrary.TryLoad(NativeLibraryBaseName, assembly, searchPath, out nint fallback))
        {
            return CacheOrFreeLoadedHandle(fallback);
        }

        return 0;
    }
}
