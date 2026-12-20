using System.Runtime.InteropServices;
using System.Text;
using NuttX.Lvgl.Interop;
using Xunit;

namespace NuttX.Lvgl.Tests;

public sealed unsafe class RuntimeAbiAndEventHubTests
{
    private static string? s_lastCapturedUtf8;

    private static void CaptureUtf8Callback(nint handle, byte* ptr)
    {
        s_lastCapturedUtf8 = Utf8StringHelper.ReadUtf8((nint)ptr);
    }

    [Fact]
    public void UnmanagedStructLayouts_MatchLvglCAbiIronCage()
    {
        Assert.Equal(16, sizeof(LvArea));
        Assert.Equal(0, (int)Marshal.OffsetOf<LvArea>(nameof(LvArea.X1)));
        Assert.Equal(4, (int)Marshal.OffsetOf<LvArea>(nameof(LvArea.Y1)));
        Assert.Equal(8, (int)Marshal.OffsetOf<LvArea>(nameof(LvArea.X2)));
        Assert.Equal(12, (int)Marshal.OffsetOf<LvArea>(nameof(LvArea.Y2)));

        Assert.Equal(8, sizeof(LvPoint));
        Assert.Equal(0, (int)Marshal.OffsetOf<LvPoint>(nameof(LvPoint.X)));
        Assert.Equal(4, (int)Marshal.OffsetOf<LvPoint>(nameof(LvPoint.Y)));

        Assert.Equal(3, sizeof(LvColor));
        Assert.Equal(0, (int)Marshal.OffsetOf<LvColor>(nameof(LvColor.Blue)));
        Assert.Equal(1, (int)Marshal.OffsetOf<LvColor>(nameof(LvColor.Green)));
        Assert.Equal(2, (int)Marshal.OffsetOf<LvColor>(nameof(LvColor.Red)));

        Assert.Equal(4, sizeof(LvColor32));
        Assert.Equal(0, (int)Marshal.OffsetOf<LvColor32>(nameof(LvColor32.Blue)));
        Assert.Equal(1, (int)Marshal.OffsetOf<LvColor32>(nameof(LvColor32.Green)));
        Assert.Equal(2, (int)Marshal.OffsetOf<LvColor32>(nameof(LvColor32.Red)));
        Assert.Equal(3, (int)Marshal.OffsetOf<LvColor32>(nameof(LvColor32.Alpha)));
    }

    [Fact]
    public void CoordAndColorHelpers_MatchLvglConstants()
    {
        Assert.Equal(0x3FFFFFFF, LvCoord.Content);
        Assert.Equal(0x20000000 | 100, LvCoord.Percent(100));

        LvColor c = LvColor.FromHex(0x1E88E5u);
        Assert.Equal(0x1E, c.Red);
        Assert.Equal(0x88, c.Green);
        Assert.Equal(0xE5, c.Blue);
        Assert.Equal(0x1E88E5u, c.ToHex());

        Assert.Equal((uint)LvPart.Indicator | (uint)LvState.Checked,
            LvStyleSelector.Combine(LvPart.Indicator, LvState.Checked));
    }

    [Fact]
    public void Utf8StringHelper_HandlesShortStackAndLongPooledStrings()
    {
        const string shortText = "你好 LVGL v9.6.1!";
        Utf8StringHelper.InvokeWithUtf8(1, shortText, &CaptureUtf8Callback);
        Assert.Equal(shortText, s_lastCapturedUtf8);

        string longText = new string('A', 400) + "-中文-" + new string('Z', 100);
        Assert.True(Encoding.UTF8.GetMaxByteCount(longText.Length) + 1 > Utf8StringHelper.StackBufferLimit);
        Utf8StringHelper.InvokeWithUtf8(2, longText, &CaptureUtf8Callback);
        Assert.Equal(longText, s_lastCapturedUtf8);
    }

    [Fact]
    public void EventHub_DispatchesEventsAndAutoReclaimsOnDelete()
    {
        LvEventHub.ClearAllForTest();

        int clickedCount = 0;
        LvObj lastTarget = LvObj.Null;
        nint clickId = LvEventHub.AllocateSlot(LvEventCode.Clicked, args =>
        {
            clickedCount++;
            lastTarget = args.Target;
        });

        int deleteCount = 0;
        nint deleteId = LvEventHub.AllocateSlot(LvEventCode.Delete, _ => deleteCount++);

        Assert.Equal(2, LvEventHub.ActiveHandlerCount);

        LvEventHub.DispatchFromNative(0x100, (uint)LvEventCode.Clicked, 0x200, clickId);
        Assert.Equal(1, clickedCount);
        Assert.Equal((nint)0x200, lastTarget.Handle);

        LvEventHub.DispatchFromNative(0x101, (uint)LvEventCode.Delete, 0x200, clickId);
        Assert.Equal(1, clickedCount);
        Assert.Equal(1, LvEventHub.ActiveHandlerCount);

        LvEventHub.DispatchFromNative(0x102, (uint)LvEventCode.Clicked, 0x200, clickId);
        Assert.Equal(1, clickedCount);

        LvEventHub.DispatchFromNative(0x103, (uint)LvEventCode.Delete, 0x300, deleteId);
        Assert.Equal(1, deleteCount);
        Assert.Equal(0, LvEventHub.ActiveHandlerCount);
    }

    [Fact]
    public void EventHub_ReentrantDeleteInsideCallback_DoesNotDeadlockAndReclaims()
    {
        LvEventHub.ClearAllForTest();

        nint selfId = 0;
        int clickCount = 0;
        selfId = LvEventHub.AllocateSlot(LvEventCode.Clicked, _ =>
        {
            clickCount++;
            // Simulate callback deleting its own widget synchronously during event dispatch.
            LvEventHub.DispatchFromNative(0x201, (uint)LvEventCode.Delete, 0x400, selfId);
        });

        Assert.Equal(1, LvEventHub.ActiveHandlerCount);
        LvEventHub.DispatchFromNative(0x200, (uint)LvEventCode.Clicked, 0x400, selfId);
        Assert.Equal(1, clickCount);
        Assert.Equal(0, LvEventHub.ActiveHandlerCount);
    }

    [Fact]
    public void EventHub_AllFilter_ReceivesEventsAndReclaimsOnDelete()
    {
        LvEventHub.ClearAllForTest();

        var received = new List<LvEventCode>();
        nint allId = LvEventHub.AllocateSlot(LvEventCode.All, args => received.Add(args.Code));

        LvEventHub.DispatchFromNative(0x300, (uint)LvEventCode.Pressed, 0x500, allId);
        LvEventHub.DispatchFromNative(0x301, (uint)LvEventCode.Clicked, 0x500, allId);
        LvEventHub.DispatchFromNative(0x302, (uint)LvEventCode.Delete, 0x500, allId);
        LvEventHub.DispatchFromNative(0x303, (uint)LvEventCode.Clicked, 0x500, allId);

        Assert.Equal([LvEventCode.Pressed, LvEventCode.Clicked, LvEventCode.Delete], received);
        Assert.Equal(0, LvEventHub.ActiveHandlerCount);
    }

    [Fact]
    public void EventHub_NativeTrampoline_SwallowsManagedExceptionsSafely()
    {
        LvEventHub.ClearAllForTest();

        nint throwingId = LvEventHub.AllocateSlot(LvEventCode.Clicked, _ =>
            throw new InvalidOperationException("Simulated callback failure"));

        Exception? escaped = Record.Exception(() =>
            LvEventHub.InvokeNativeTrampolineForTest(0x400, (uint)LvEventCode.Clicked, 0x600, throwingId));

        Assert.Null(escaped);
        LvEventHub.InvokeNativeTrampolineForTest(0x401, (uint)LvEventCode.Delete, 0x600, throwingId);
        Assert.Equal(0, LvEventHub.ActiveHandlerCount);
    }

    [Fact]
    public void EventHub_PreprocessFlagWithAllAndDelete_DispatchesAndReclaimsOnDelete()
    {
        LvEventHub.ClearAllForTest();

        int allPreCount = 0;
        nint allPreId = LvEventHub.AllocateSlot(LvEventCode.All | LvEventCode.Preprocess, _ => allPreCount++);

        int delPreCount = 0;
        nint delPreId = LvEventHub.AllocateSlot(LvEventCode.Delete | LvEventCode.Preprocess, _ => delPreCount++);

        LvEventHub.DispatchFromNative(0x500, (uint)LvEventCode.Clicked, 0x700, allPreId);
        LvEventHub.DispatchFromNative(0x501, (uint)LvEventCode.Delete, 0x700, allPreId);
        Assert.Equal(2, allPreCount);

        LvEventHub.DispatchFromNative(0x502, (uint)LvEventCode.Delete, 0x701, delPreId);
        Assert.Equal(1, delPreCount);
        Assert.Equal(0, LvEventHub.ActiveHandlerCount);
    }
}
