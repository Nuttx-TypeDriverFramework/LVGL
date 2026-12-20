using LvglSimulatorSample.UI;
using NuttX.Lvgl;
using NuttX.Lvgl.Simulator;

LvSimulator.Run(800, 480, "NuttX LVGL Simulator Demo", screen =>
{
    var ui = new DemoScreen(screen);

    int clickCount = 0;

    void RefreshStatus()
    {
        int brightness = ui.BrightnessSlider.GetValue();
        bool powerOn = ui.PowerSwitch.IsChecked;
        ui.BrightnessBar.SetValue(brightness);
        ui.StatusLabel.SetText($"Clicks: {clickCount} | Brightness: {brightness}% | Power: {(powerOn ? "ON" : "OFF")}");
    }

    ui.CountButton.OnClick(_ =>
    {
        clickCount++;
        ui.CountButtonLabel.SetText($"Click Me ({clickCount})");
        RefreshStatus();
    });

    ui.BrightnessSlider.Obj.AddEventCallback(LvEventCode.ValueChanged, _ => RefreshStatus());
    ui.PowerSwitch.Obj.AddEventCallback(LvEventCode.ValueChanged, _ => RefreshStatus());
});
