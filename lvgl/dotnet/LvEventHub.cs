using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using NuttX.Lvgl.Interop;

namespace NuttX.Lvgl;

public readonly struct LvEventArgs
{
    public nint EventHandle { get; }
    public LvEventCode Code { get; }
    public LvObj Target { get; }

    public LvEventArgs(nint eventHandle, LvEventCode code, LvObj target)
    {
        EventHandle = eventHandle;
        Code = code;
        Target = target;
    }
}

public static unsafe class LvEventHub
{
    private readonly struct Slot
    {
        public readonly LvEventCode Filter;
        public readonly Action<LvEventArgs> Handler;

        public Slot(LvEventCode filter, Action<LvEventArgs> handler)
        {
            Filter = filter;
            Handler = handler;
        }
    }

    private static readonly Lock s_lock = new();
    private static readonly Dictionary<nint, Slot> s_slots = new();
    private static nint s_nextId;

    public static int ActiveHandlerCount
    {
        get
        {
            lock (s_lock)
            {
                return s_slots.Count;
            }
        }
    }

    public static nint Register(LvObj obj, LvEventCode filter, Action<LvEventArgs> handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        if (obj.IsNull)
        {
            return 0;
        }

        nint id = AllocateSlot(filter, handler);
        bool registered = false;
        try
        {
            nint dsc = LvNative.ObjAddEventCb(obj.Handle, &NativeTrampoline, (uint)filter, id);
            registered = dsc != 0;
            return registered ? id : 0;
        }
        finally
        {
            if (!registered)
            {
                RemoveSlot(id);
            }
        }
    }

    internal static nint AllocateSlot(LvEventCode filter, Action<LvEventArgs> handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        lock (s_lock)
        {
            nint id;
            do
            {
                id = ++s_nextId;
            }
            while (id == 0 || s_slots.ContainsKey(id));

            s_slots[id] = new Slot(filter, handler);
            return id;
        }
    }

    internal static bool RemoveSlot(nint id)
    {
        lock (s_lock)
        {
            return s_slots.Remove(id);
        }
    }

    internal static void ClearAllForTest()
    {
        lock (s_lock)
        {
            s_slots.Clear();
        }
    }

    internal static void DispatchFromNative(nint eventHandle, uint eventCode, nint targetHandle, nint userId)
    {
        LvEventCode code = (LvEventCode)eventCode;
        Slot slot;
        bool found;

        lock (s_lock)
        {
            if (code == LvEventCode.Delete)
            {
                found = s_slots.Remove(userId, out slot);
            }
            else
            {
                found = s_slots.TryGetValue(userId, out slot);
            }
        }

        if (!found)
        {
            return;
        }

        LvEventCode baseFilter = (LvEventCode)((uint)slot.Filter & ~(uint)LvEventCode.Preprocess);
        if (code == LvEventCode.Delete && baseFilter != LvEventCode.All && baseFilter != LvEventCode.Delete)
        {
            return;
        }

        slot.Handler(new LvEventArgs(eventHandle, code, new LvObj(targetHandle)));
    }

    internal static void InvokeNativeTrampolineForTest(
        nint eventHandle,
        uint eventCode,
        nint targetHandle,
        nint userId)
    {
        delegate* unmanaged[Cdecl]<nint, uint, nint, nint, void> fn = &NativeTrampoline;
        fn(eventHandle, eventCode, targetHandle, userId);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void NativeTrampoline(nint eventHandle, uint eventCode, nint targetHandle, nint userId)
    {
        try
        {
            DispatchFromNative(eventHandle, eventCode, targetHandle, userId);
        }
        catch
        {
            // Never allow managed exceptions to unwind across native C frames.
        }
    }
}
