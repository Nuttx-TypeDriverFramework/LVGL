using NuttX.Lvgl.Interop;

namespace NuttX.Lvgl;

public readonly struct LvScreen
{
    public LvObj Obj { get; }
    public LvScreen(LvObj obj) => Obj = obj;

    public static LvScreen Create() => new(LvObj.Create());
    public void Load() => LvPort.LoadScreen(this);

    public static implicit operator LvObj(LvScreen widget) => widget.Obj;
}

public readonly unsafe struct LvLabel
{
    public LvObj Obj { get; }
    public LvLabel(LvObj obj) => Obj = obj;

    public static LvLabel Create(LvObj parent) => new(new LvObj(LvNative.LabelCreate(parent.Handle)));

    public void SetText(ReadOnlySpan<char> text) =>
        Utf8StringHelper.InvokeWithUtf8(Obj.Handle, text, &LvNative.LabelSetText);

    public string GetText() => Utf8StringHelper.ReadUtf8(LvNative.LabelGetText(Obj.Handle));

    public static implicit operator LvObj(LvLabel widget) => widget.Obj;
}

public readonly struct LvButton
{
    public LvObj Obj { get; }
    public LvButton(LvObj obj) => Obj = obj;

    public static LvButton Create(LvObj parent) => new(new LvObj(LvNative.ButtonCreate(parent.Handle)));

    public nint OnClick(Action<LvEventArgs> handler) => Obj.AddEventCallback(LvEventCode.Clicked, handler);

    public static implicit operator LvObj(LvButton widget) => widget.Obj;
}

public readonly struct LvSlider
{
    public LvObj Obj { get; }
    public LvSlider(LvObj obj) => Obj = obj;

    public static LvSlider Create(LvObj parent) => new(new LvObj(LvNative.SliderCreate(parent.Handle)));

    public void SetValue(int value, bool animate = false) => LvNative.SliderSetValue(Obj.Handle, value, animate);
    public int GetValue() => LvNative.SliderGetValue(Obj.Handle);
    public void SetRange(int min, int max) => LvNative.SliderSetRange(Obj.Handle, min, max);
    public void SetMinValue(int min) => LvNative.SliderSetMinValue(Obj.Handle, min);
    public void SetMaxValue(int max) => LvNative.SliderSetMaxValue(Obj.Handle, max);

    public static implicit operator LvObj(LvSlider widget) => widget.Obj;
}

public readonly struct LvBar
{
    public LvObj Obj { get; }
    public LvBar(LvObj obj) => Obj = obj;

    public static LvBar Create(LvObj parent) => new(new LvObj(LvNative.BarCreate(parent.Handle)));

    public void SetValue(int value, bool animate = false) => LvNative.BarSetValue(Obj.Handle, value, animate);
    public int GetValue() => LvNative.BarGetValue(Obj.Handle);
    public void SetRange(int min, int max) => LvNative.BarSetRange(Obj.Handle, min, max);
    public void SetMinValue(int min) => LvNative.BarSetMinValue(Obj.Handle, min);
    public void SetMaxValue(int max) => LvNative.BarSetMaxValue(Obj.Handle, max);

    public static implicit operator LvObj(LvBar widget) => widget.Obj;
}

public readonly struct LvSwitch
{
    public LvObj Obj { get; }
    public LvSwitch(LvObj obj) => Obj = obj;

    public static LvSwitch Create(LvObj parent) => new(new LvObj(LvNative.SwitchCreate(parent.Handle)));

    public bool IsChecked => Obj.HasState(LvState.Checked);

    public void SetChecked(bool isChecked)
    {
        if (isChecked)
        {
            Obj.AddState(LvState.Checked);
        }
        else
        {
            Obj.RemoveState(LvState.Checked);
        }
    }

    public static implicit operator LvObj(LvSwitch widget) => widget.Obj;
}

public readonly unsafe struct LvCheckbox
{
    public LvObj Obj { get; }
    public LvCheckbox(LvObj obj) => Obj = obj;

    public static LvCheckbox Create(LvObj parent) => new(new LvObj(LvNative.CheckboxCreate(parent.Handle)));

    public void SetText(ReadOnlySpan<char> text) =>
        Utf8StringHelper.InvokeWithUtf8(Obj.Handle, text, &LvNative.CheckboxSetText);

    public string GetText() => Utf8StringHelper.ReadUtf8(LvNative.CheckboxGetText(Obj.Handle));

    public bool IsChecked => Obj.HasState(LvState.Checked);

    public void SetChecked(bool isChecked)
    {
        if (isChecked)
        {
            Obj.AddState(LvState.Checked);
        }
        else
        {
            Obj.RemoveState(LvState.Checked);
        }
    }

    public static implicit operator LvObj(LvCheckbox widget) => widget.Obj;
}

public readonly struct LvArc
{
    public LvObj Obj { get; }
    public LvArc(LvObj obj) => Obj = obj;

    public static LvArc Create(LvObj parent) => new(new LvObj(LvNative.ArcCreate(parent.Handle)));

    public void SetValue(int value) => LvNative.ArcSetValue(Obj.Handle, value);
    public int GetValue() => LvNative.ArcGetValue(Obj.Handle);
    public void SetRange(int min, int max) => LvNative.ArcSetRange(Obj.Handle, min, max);
    public void SetMinValue(int min) => LvNative.ArcSetMinValue(Obj.Handle, min);
    public void SetMaxValue(int max) => LvNative.ArcSetMaxValue(Obj.Handle, max);
    public void SetBgAngles(int startAngle, int endAngle) => LvNative.ArcSetBgAngles(Obj.Handle, startAngle, endAngle);
    public void SetRotation(int rotation) => LvNative.ArcSetRotation(Obj.Handle, rotation);

    public static implicit operator LvObj(LvArc widget) => widget.Obj;
}

public readonly unsafe struct LvTextarea
{
    public LvObj Obj { get; }
    public LvTextarea(LvObj obj) => Obj = obj;

    public static LvTextarea Create(LvObj parent) => new(new LvObj(LvNative.TextareaCreate(parent.Handle)));

    public void SetText(ReadOnlySpan<char> text) =>
        Utf8StringHelper.InvokeWithUtf8(Obj.Handle, text, &LvNative.TextareaSetText);

    public string GetText() => Utf8StringHelper.ReadUtf8(LvNative.TextareaGetText(Obj.Handle));

    public void SetPlaceholderText(ReadOnlySpan<char> text) =>
        Utf8StringHelper.InvokeWithUtf8(Obj.Handle, text, &LvNative.TextareaSetPlaceholderText);

    public void SetOneLine(bool oneLine) => LvNative.TextareaSetOneLine(Obj.Handle, oneLine);
    public void SetPasswordMode(bool passwordMode) => LvNative.TextareaSetPasswordMode(Obj.Handle, passwordMode);
    public void SetMaxLength(uint maxLength) => LvNative.TextareaSetMaxLength(Obj.Handle, maxLength);

    public static implicit operator LvObj(LvTextarea widget) => widget.Obj;
}

public readonly unsafe struct LvDropdown
{
    public LvObj Obj { get; }
    public LvDropdown(LvObj obj) => Obj = obj;

    public static LvDropdown Create(LvObj parent) => new(new LvObj(LvNative.DropdownCreate(parent.Handle)));

    public void SetOptions(ReadOnlySpan<char> options) =>
        Utf8StringHelper.InvokeWithUtf8(Obj.Handle, options, &LvNative.DropdownSetOptions);

    public void SetSelected(uint index) => LvNative.DropdownSetSelected(Obj.Handle, index);
    public uint GetSelected() => LvNative.DropdownGetSelected(Obj.Handle);
    public uint GetOptionCount() => LvNative.DropdownGetOptionCount(Obj.Handle);

    public static implicit operator LvObj(LvDropdown widget) => widget.Obj;
}

public readonly unsafe struct LvRoller
{
    public LvObj Obj { get; }
    public LvRoller(LvObj obj) => Obj = obj;

    public static LvRoller Create(LvObj parent) => new(new LvObj(LvNative.RollerCreate(parent.Handle)));

    public void SetOptions(ReadOnlySpan<char> options, LvRollerMode mode = LvRollerMode.Normal) =>
        Utf8StringHelper.InvokeWithUtf8AndUInt(Obj.Handle, options, (uint)mode, &LvNative.RollerSetOptions);

    public void SetSelected(uint index, bool animate = false) => LvNative.RollerSetSelected(Obj.Handle, index, animate);
    public uint GetSelected() => LvNative.RollerGetSelected(Obj.Handle);
    public void SetVisibleRowCount(uint count) => LvNative.RollerSetVisibleRowCount(Obj.Handle, count);

    public static implicit operator LvObj(LvRoller widget) => widget.Obj;
}

public readonly struct LvSpinner
{
    public LvObj Obj { get; }
    public LvSpinner(LvObj obj) => Obj = obj;

    public static LvSpinner Create(LvObj parent) => new(new LvObj(LvNative.SpinnerCreate(parent.Handle)));

    public void SetAnimParams(uint durationMs, uint arcAngle) =>
        LvNative.SpinnerSetAnimParams(Obj.Handle, durationMs, arcAngle);

    public static implicit operator LvObj(LvSpinner widget) => widget.Obj;
}
