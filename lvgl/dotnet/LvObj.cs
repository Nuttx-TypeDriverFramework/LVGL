using NuttX.Lvgl.Interop;

namespace NuttX.Lvgl;

public readonly struct LvObj : IEquatable<LvObj>
{
    public nint Handle { get; }
    public bool IsNull => Handle == 0;

    public LvObj(nint handle) => Handle = handle;

    public static LvObj Null => default;

    public static LvObj Create(LvObj parent = default) => new(LvNative.ObjCreate(parent.Handle));

    public void Delete() => LvNative.ObjDelete(Handle);

    public void Clean() => LvNative.ObjClean(Handle);

    public void SetPos(int x, int y) => LvNative.ObjSetPos(Handle, x, y);

    public void SetX(int x) => LvNative.ObjSetX(Handle, x);

    public void SetY(int y) => LvNative.ObjSetY(Handle, y);

    public void SetSize(int width, int height) => LvNative.ObjSetSize(Handle, width, height);

    public void SetWidth(int width) => LvNative.ObjSetWidth(Handle, width);

    public void SetHeight(int height) => LvNative.ObjSetHeight(Handle, height);

    public void Align(LvAlign align, int xOfs = 0, int yOfs = 0) =>
        LvNative.ObjAlign(Handle, (uint)align, xOfs, yOfs);

    public void Center() => LvNative.ObjCenter(Handle);

    public void AddFlag(LvObjFlag flag) => LvNative.ObjAddFlag(Handle, (uint)flag);

    public void RemoveFlag(LvObjFlag flag) => LvNative.ObjRemoveFlag(Handle, (uint)flag);

    public bool HasFlag(LvObjFlag flag) => LvNative.ObjHasFlag(Handle, (uint)flag);

    public void AddState(LvState state) => LvNative.ObjAddState(Handle, (uint)state);

    public void RemoveState(LvState state) => LvNative.ObjRemoveState(Handle, (uint)state);

    public bool HasState(LvState state) => LvNative.ObjHasState(Handle, (uint)state);

    public void SetFlexFlow(LvFlexFlow flow) => LvNative.ObjSetFlexFlow(Handle, (uint)flow);

    public void SetFlexAlign(LvFlexAlign mainPlace, LvFlexAlign crossPlace, LvFlexAlign trackCrossPlace) =>
        LvNative.ObjSetFlexAlign(Handle, (uint)mainPlace, (uint)crossPlace, (uint)trackCrossPlace);

    public void SetFlexGrow(byte grow) => LvNative.ObjSetFlexGrow(Handle, grow);

    public void AddStyle(LvStyle style, uint selector = LvStyleSelector.Default)
    {
        ArgumentNullException.ThrowIfNull(style);
        ObjectDisposedException.ThrowIf(style.IsDisposed, style);
        LvNative.ObjAddStyle(Handle, style.Handle, selector);
    }

    public void SetStyleBgColor(uint hexRgb, uint selector = LvStyleSelector.Default) =>
        LvNative.ObjSetStyleBgColorHex(Handle, hexRgb, selector);

    public void SetStyleTextColor(uint hexRgb, uint selector = LvStyleSelector.Default) =>
        LvNative.ObjSetStyleTextColorHex(Handle, hexRgb, selector);

    public void SetStyleBgOpa(LvOpa opa, uint selector = LvStyleSelector.Default) =>
        LvNative.ObjSetStyleBgOpa(Handle, (byte)opa, selector);

    public void SetStyleBgOpa(byte opa, uint selector = LvStyleSelector.Default) =>
        LvNative.ObjSetStyleBgOpa(Handle, opa, selector);

    public void SetStyleRadius(int radius, uint selector = LvStyleSelector.Default) =>
        LvNative.ObjSetStyleRadius(Handle, radius, selector);

    public void SetStylePadAll(int pad, uint selector = LvStyleSelector.Default) =>
        LvNative.ObjSetStylePadAll(Handle, pad, selector);

    public void SetStylePadRow(int pad, uint selector = LvStyleSelector.Default) =>
        LvNative.ObjSetStylePadRow(Handle, pad, selector);

    public void SetStylePadColumn(int pad, uint selector = LvStyleSelector.Default) =>
        LvNative.ObjSetStylePadColumn(Handle, pad, selector);

    public void SetStyleBorderWidth(int width, uint selector = LvStyleSelector.Default) =>
        LvNative.ObjSetStyleBorderWidth(Handle, width, selector);

    public void SetStyleBorderColor(uint hexRgb, uint selector = LvStyleSelector.Default) =>
        LvNative.ObjSetStyleBorderColorHex(Handle, hexRgb, selector);

    public void SetStyleTextFontSize(uint fontSize, uint selector = LvStyleSelector.Default) =>
        LvNative.ObjSetStyleTextFontSize(Handle, fontSize, selector);

    public nint AddEventCallback(LvEventCode filter, Action<LvEventArgs> handler) =>
        LvEventHub.Register(this, filter, handler);

    public bool Equals(LvObj other) => Handle == other.Handle;

    public override bool Equals(object? obj) => obj is LvObj other && Equals(other);

    public override int GetHashCode() => Handle.GetHashCode();

    public static bool operator ==(LvObj left, LvObj right) => left.Handle == right.Handle;

    public static bool operator !=(LvObj left, LvObj right) => left.Handle != right.Handle;
}
