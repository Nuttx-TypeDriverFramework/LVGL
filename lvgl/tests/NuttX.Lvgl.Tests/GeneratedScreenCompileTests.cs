using NuttX.Lvgl.Tests.Generated;
using Xunit;

namespace NuttX.Lvgl.Tests;

public sealed class GeneratedScreenCompileTests
{
    // Compile-time verification that `new SampleScreen(parent)` and every strongly-typed
    // generated property bind cleanly under TreatWarningsAsErrors.
    private static (LvObj Root, LvLabel Title, LvButton Button, LvLabel ButtonLabel,
        LvSlider Slider, LvBar Bar, LvSwitch Switch, LvCheckbox Checkbox,
        LvArc Arc, LvTextarea Textarea, LvDropdown Dropdown, LvRoller Roller, LvSpinner Spinner)
        CreateScreenTyped(LvObj parent)
    {
        var screen = new SampleScreen(parent);
        return (
            screen.Root,
            screen.TitleLabel,
            screen.ActionButton,
            screen.ActionButtonLabel,
            screen.VolumeSlider,
            screen.ProgressBar,
            screen.PowerSwitch,
            screen.AgreeCheck,
            screen.GaugeArc,
            screen.NoteInput,
            screen.ModeDropdown,
            screen.OptionRoller,
            screen.LoadingSpinner);
    }

    [Fact]
    public void SampleScreen_GeneratedClassAndProperties_HaveExpectedTypes()
    {
        Func<LvObj, (LvObj, LvLabel, LvButton, LvLabel, LvSlider, LvBar, LvSwitch, LvCheckbox, LvArc, LvTextarea, LvDropdown, LvRoller, LvSpinner)> factory = CreateScreenTyped;
        Assert.NotNull(factory);

        Type screenType = typeof(SampleScreen);
        Assert.Equal("NuttX.Lvgl.Tests.Generated", screenType.Namespace);
        Assert.True(screenType.IsSealed);
        Assert.NotNull(screenType.GetConstructor([typeof(LvObj)]));
        Assert.Equal(typeof(LvObj), screenType.GetProperty(nameof(SampleScreen.Root))?.PropertyType);
        Assert.Equal(typeof(LvLabel), screenType.GetProperty(nameof(SampleScreen.TitleLabel))?.PropertyType);
        Assert.Equal(typeof(LvButton), screenType.GetProperty(nameof(SampleScreen.ActionButton))?.PropertyType);
        Assert.Equal(typeof(LvSlider), screenType.GetProperty(nameof(SampleScreen.VolumeSlider))?.PropertyType);
        Assert.Equal(typeof(LvBar), screenType.GetProperty(nameof(SampleScreen.ProgressBar))?.PropertyType);
        Assert.Equal(typeof(LvSwitch), screenType.GetProperty(nameof(SampleScreen.PowerSwitch))?.PropertyType);
        Assert.Equal(typeof(LvCheckbox), screenType.GetProperty(nameof(SampleScreen.AgreeCheck))?.PropertyType);
        Assert.Equal(typeof(LvArc), screenType.GetProperty(nameof(SampleScreen.GaugeArc))?.PropertyType);
        Assert.Equal(typeof(LvTextarea), screenType.GetProperty(nameof(SampleScreen.NoteInput))?.PropertyType);
        Assert.Equal(typeof(LvDropdown), screenType.GetProperty(nameof(SampleScreen.ModeDropdown))?.PropertyType);
        Assert.Equal(typeof(LvRoller), screenType.GetProperty(nameof(SampleScreen.OptionRoller))?.PropertyType);
        Assert.Equal(typeof(LvSpinner), screenType.GetProperty(nameof(SampleScreen.LoadingSpinner))?.PropertyType);
    }
}
