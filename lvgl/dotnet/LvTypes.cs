using System.Runtime.InteropServices;

namespace NuttX.Lvgl;

[StructLayout(LayoutKind.Sequential)]
public struct LvArea
{
    public int X1;
    public int Y1;
    public int X2;
    public int Y2;

    public LvArea(int x1, int y1, int x2, int y2)
    {
        X1 = x1;
        Y1 = y1;
        X2 = x2;
        Y2 = y2;
    }

    public readonly int Width => X2 - X1 + 1;
    public readonly int Height => Y2 - Y1 + 1;
}

[StructLayout(LayoutKind.Sequential)]
public struct LvPoint
{
    public int X;
    public int Y;

    public LvPoint(int x, int y)
    {
        X = x;
        Y = y;
    }
}

[StructLayout(LayoutKind.Sequential)]
public struct LvColor
{
    public byte Blue;
    public byte Green;
    public byte Red;

    public LvColor(byte red, byte green, byte blue)
    {
        Blue = blue;
        Green = green;
        Red = red;
    }

    public static LvColor FromHex(uint hex) =>
        new((byte)((hex >> 16) & 0xFF), (byte)((hex >> 8) & 0xFF), (byte)(hex & 0xFF));

    public readonly uint ToHex() => ((uint)Red << 16) | ((uint)Green << 8) | Blue;
}

[StructLayout(LayoutKind.Sequential)]
public struct LvColor32
{
    public byte Blue;
    public byte Green;
    public byte Red;
    public byte Alpha;

    public LvColor32(byte red, byte green, byte blue, byte alpha = 0xFF)
    {
        Blue = blue;
        Green = green;
        Red = red;
        Alpha = alpha;
    }
}

public static class LvCoord
{
    private const int CoordTypeShift = 29;
    private const int CoordTypeSpec = 1 << CoordTypeShift;
    private const int CoordMax = (1 << CoordTypeShift) - 1;
    private const int PctPosMax = (CoordMax - 1) / 2;

    public const int Content = CoordMax | CoordTypeSpec;

    public static int Percent(int pct)
    {
        int encoded = pct < 0
            ? PctPosMax - Math.Max(pct, -PctPosMax)
            : Math.Min(pct, PctPosMax);
        return encoded | CoordTypeSpec;
    }
}

public enum LvAlign : uint
{
    Default = 0,
    TopLeft = 1,
    TopMid = 2,
    TopRight = 3,
    BottomLeft = 4,
    BottomMid = 5,
    BottomRight = 6,
    LeftMid = 7,
    RightMid = 8,
    Center = 9,
    OutTopLeft = 10,
    OutTopMid = 11,
    OutTopRight = 12,
    OutBottomLeft = 13,
    OutBottomMid = 14,
    OutBottomRight = 15,
    OutLeftTop = 16,
    OutLeftMid = 17,
    OutLeftBottom = 18,
    OutRightTop = 19,
    OutRightMid = 20,
    OutRightBottom = 21,
}

public enum LvEventCode : uint
{
    All = 0,
    Pressed = 1,
    Pressing = 2,
    PressLost = 3,
    ShortClicked = 4,
    SingleClicked = 5,
    DoubleClicked = 6,
    TripleClicked = 7,
    LongPressed = 8,
    LongPressedRepeat = 9,
    Clicked = 10,
    Released = 11,
    ScrollBegin = 12,
    ScrollThrowBegin = 13,
    ScrollEnd = 14,
    Scroll = 15,
    Gesture = 16,
    GestureUp = 17,
    GestureDown = 18,
    GestureLeft = 19,
    GestureRight = 20,
    Key = 21,
    Rotary = 22,
    Focused = 23,
    Defocused = 24,
    Leave = 25,
    HitTest = 26,
    IndevReset = 27,
    HoverOver = 28,
    HoverLeave = 29,
    ValueChanged = 39,
    Insert = 40,
    Refresh = 41,
    Ready = 42,
    Cancel = 43,
    StateChanged = 44,
    Checked = 45,
    Unchecked = 46,
    Create = 47,
    Delete = 48,
    Preprocess = 0x8000,
}

public enum LvPart : uint
{
    Main = 0x000000,
    Scrollbar = 0x010000,
    Indicator = 0x020000,
    Knob = 0x030000,
    Selected = 0x040000,
    Items = 0x050000,
    Cursor = 0x060000,
    CustomFirst = 0x080000,
    Any = 0x0F0000,
}

[Flags]
public enum LvState : uint
{
    Default = 0,
    Alt = 1u << 0,
    Checked = 1u << 2,
    Focused = 1u << 3,
    FocusKey = 1u << 4,
    Edited = 1u << 5,
    Hovered = 1u << 6,
    Pressed = 1u << 7,
    Scrolled = 1u << 8,
    Disabled = 1u << 9,
    User1 = 1u << 12,
    User2 = 1u << 13,
    User3 = 1u << 14,
    User4 = 1u << 15,
    Any = 0xFFFF,
}

public enum LvFlexFlow : uint
{
    Row = 0x00,
    Column = 0x01,
    RowWrap = 0x04,
    ColumnWrap = 0x05,
    RowReverse = 0x08,
    ColumnReverse = 0x09,
    RowWrapReverse = 0x0C,
    ColumnWrapReverse = 0x0D,
}

public enum LvFlexAlign : uint
{
    Start = 0,
    End = 1,
    Center = 2,
    SpaceEvenly = 3,
    SpaceAround = 4,
    SpaceBetween = 5,
}

[Flags]
public enum LvObjFlag : uint
{
    None = 0,
    Hidden = 1u << 0,
    Clickable = 1u << 1,
    ClickFocusable = 1u << 2,
    Checkable = 1u << 3,
    Scrollable = 1u << 4,
    ScrollElastic = 1u << 5,
    ScrollMomentum = 1u << 6,
    ScrollOne = 1u << 7,
    ScrollChainHor = 1u << 8,
    ScrollChainVer = 1u << 9,
    ScrollChain = ScrollChainHor | ScrollChainVer,
    ScrollOnFocus = 1u << 10,
    ScrollWithArrow = 1u << 11,
    Snappable = 1u << 12,
    PressLock = 1u << 13,
    EventBubble = 1u << 14,
    GestureBubble = 1u << 15,
    AdvHittest = 1u << 16,
    IgnoreLayout = 1u << 17,
    Floating = 1u << 18,
    SendDrawTaskEvents = 1u << 19,
    OverflowVisible = 1u << 20,
    EventTrickle = 1u << 21,
    StateTrickle = 1u << 22,
    FlexInNewTrack = 1u << 23,
}

public enum LvOpa : byte
{
    Transp = 0,
    Opa0 = 0,
    Opa10 = 25,
    Opa20 = 51,
    Opa30 = 76,
    Opa40 = 102,
    Opa50 = 127,
    Opa60 = 153,
    Opa70 = 178,
    Opa80 = 204,
    Opa90 = 229,
    Opa100 = 255,
    Cover = 255,
}

public enum LvRollerMode : uint
{
    Normal = 0,
    Infinite = 1,
}

public static class LvStyleSelector
{
    public const uint Default = 0;

    public static uint Combine(LvPart part, LvState state = LvState.Default) =>
        (uint)part | (uint)state;
}
