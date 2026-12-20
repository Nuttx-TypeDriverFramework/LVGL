using NuttX.Lvgl;
using NuttX.Lvgl.Simulator;
using NuttX.Lvgl.Tests.Generated;
using Xunit;

namespace NuttX.Lvgl.Simulator.Tests;

[CollectionDefinition("LvglSimulatorSerial", DisableParallelization = true)]
public sealed class LvglSimulatorSerialCollection;

[Collection("LvglSimulatorSerial")]
public sealed class SimulatorEndToEndTests : IDisposable
{
    public SimulatorEndToEndTests()
    {
        LvSimulator.InitializeHeadless(480, 320);
    }

    public void Dispose()
    {
        LvSimulator.Shutdown();
    }

    [Fact]
    public void XmlGeneratedSampleScreen_InstantiatesRealLvglObjects_AndRendersWithoutCrash()
    {
        var screen = new SampleScreen(LvObj.Null);
        LvPort.LoadScreen(screen.Root);

        Assert.False(screen.Root.IsNull);
        Assert.False(screen.TitleLabel.Obj.IsNull);
        Assert.False(screen.ActionButton.Obj.IsNull);
        Assert.False(screen.ActionButtonLabel.Obj.IsNull);
        Assert.False(screen.VolumeSlider.Obj.IsNull);
        Assert.False(screen.ProgressBar.Obj.IsNull);
        Assert.False(screen.PowerSwitch.Obj.IsNull);
        Assert.False(screen.AgreeCheck.Obj.IsNull);
        Assert.False(screen.GaugeArc.Obj.IsNull);
        Assert.False(screen.NoteInput.Obj.IsNull);
        Assert.False(screen.ModeDropdown.Obj.IsNull);
        Assert.False(screen.OptionRoller.Obj.IsNull);
        Assert.False(screen.LoadingSpinner.Obj.IsNull);

        Assert.Equal("NuttX LVGL Demo", screen.TitleLabel.GetText());
        Assert.Equal("Start", screen.ActionButtonLabel.GetText());
        Assert.Equal(42, screen.VolumeSlider.GetValue());
        Assert.Equal(75, screen.ProgressBar.GetValue());
        Assert.True(screen.PowerSwitch.IsChecked);
        Assert.False(screen.AgreeCheck.IsChecked);
        Assert.Equal("Enable telemetry", screen.AgreeCheck.GetText());
        Assert.Equal(180, screen.GaugeArc.GetValue());
        Assert.Equal("Ready", screen.NoteInput.GetText());
        Assert.Equal(3u, screen.ModeDropdown.GetOptionCount());

        for (int i = 0; i < 5; i++)
        {
            LvSimulator.Step();
        }

        Assert.True(LvSimulator.IsOpen);
    }

    [Fact]
    public void ClickedEvent_RoundTripsThroughNativeTrampoline_IntoManagedHandler()
    {
        var screen = new SampleScreen(LvPort.ActiveScreen());

        int clickCount = 0;
        LvEventCode receivedCode = default;
        LvObj receivedTarget = default;

        nint id = screen.ActionButton.OnClick(e =>
        {
            clickCount++;
            receivedCode = e.Code;
            receivedTarget = e.Target;
        });

        Assert.NotEqual(0, id);
        Assert.Equal(1, LvEventHub.ActiveHandlerCount);

        LvSimulator.SendEvent(screen.ActionButton, LvEventCode.Clicked);

        Assert.Equal(1, clickCount);
        Assert.Equal(LvEventCode.Clicked, receivedCode);
        Assert.Equal(screen.ActionButton.Obj, receivedTarget);

        screen.ActionButton.Obj.Delete();
        Assert.Equal(0, LvEventHub.ActiveHandlerCount);
    }

    [Fact]
    public void MultipleCallbacksAndReentrantSelfDelete_CleanUpAllSlotsWithoutCrashOrDeadlock()
    {
        LvScreen active = LvPort.ActiveScreen();
        LvButton btn = LvButton.Create(active);
        Assert.False(btn.Obj.IsNull);

        int clickFired = 0;
        int deleteFired = 0;
        int valueChangedFired = 0;

        nint id1 = btn.OnClick(e =>
        {
            clickFired++;
            e.Target.Delete();
        });
        nint id2 = btn.Obj.AddEventCallback(LvEventCode.Delete, _ => deleteFired++);
        nint id3 = btn.Obj.AddEventCallback(LvEventCode.ValueChanged, _ => valueChangedFired++);

        Assert.NotEqual(0, id1);
        Assert.NotEqual(0, id2);
        Assert.NotEqual(0, id3);
        Assert.Equal(3, LvEventHub.ActiveHandlerCount);

        LvSimulator.SendEvent(btn, LvEventCode.Clicked);

        Assert.Equal(1, clickFired);
        Assert.Equal(1, deleteFired);
        Assert.Equal(0, valueChangedFired);
        Assert.Equal(0, LvEventHub.ActiveHandlerCount);

        LvSimulator.Step();
    }

    [Fact]
    public void LvStyle_CreateConfigureAttachAndDispose_WorksAgainstRealLvgl()
    {
        LvScreen active = LvPort.ActiveScreen();
        LvObj box = LvObj.Create(active);
        Assert.False(box.IsNull);

        using var style = new LvStyle();
        Assert.NotEqual(0, style.Handle);
        Assert.False(style.IsDisposed);

        style
            .SetBgColor(0x1E88E5)
            .SetTextColor(0xFFFFFF)
            .SetBorderColor(0x90CAF9)
            .SetBgOpa(LvOpa.Cover)
            .SetRadius(12)
            .SetBorderWidth(2)
            .SetPadAll(10)
            .SetPadRow(6)
            .SetPadColumn(8);

        box.SetSize(120, 80);
        box.AddStyle(style);

        LvSimulator.Step();

        box.Delete();
        style.Dispose();
        style.Dispose(); // Idempotent second dispose

        Assert.True(style.IsDisposed);
    }

    [Fact]
    public void Headless_RepeatedInitAndShutdown_SucceedsCleanly()
    {
        LvSimulator.Shutdown();
        Assert.False(LvSimulator.IsOpen);

        LvSimulator.InitializeHeadless(320, 240);
        Assert.True(LvSimulator.IsOpen);

        LvLabel label = LvLabel.Create(LvPort.ActiveScreen());
        Assert.False(label.Obj.IsNull);
        label.SetText("Reinitialized");
        Assert.Equal("Reinitialized", label.GetText());
        LvSimulator.Step();

        LvSimulator.Shutdown();
        Assert.False(LvSimulator.IsOpen);

        LvSimulator.InitializeHeadless(480, 320);
        Assert.True(LvSimulator.IsOpen);
        LvSimulator.Step();
    }

    [Fact]
    public void Headless_OversizedResolution_ThrowsInvalidOperationException()
    {
        LvSimulator.Shutdown();

        Assert.Throws<InvalidOperationException>(() => LvSimulator.InitializeHeadless(32768, 32768));
        Assert.False(LvSimulator.IsOpen);
    }
}
