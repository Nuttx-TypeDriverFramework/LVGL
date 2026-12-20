using NuttX.Lvgl.Interop;

namespace NuttX.Lvgl;

public sealed class LvStyle : IDisposable
{
    private nint _handle;

    public LvStyle()
    {
        _handle = LvNative.StyleCreate();
        if (_handle == 0)
        {
            throw new OutOfMemoryException("Failed to allocate native lv_style_t.");
        }
    }

    public nint Handle => _handle;
    public bool IsDisposed => _handle == 0;

    public LvStyle SetBgColor(uint hexRgb)
    {
        ThrowIfDisposed();
        LvNative.StyleSetBgColorHex(_handle, hexRgb);
        return this;
    }

    public LvStyle SetTextColor(uint hexRgb)
    {
        ThrowIfDisposed();
        LvNative.StyleSetTextColorHex(_handle, hexRgb);
        return this;
    }

    public LvStyle SetBorderColor(uint hexRgb)
    {
        ThrowIfDisposed();
        LvNative.StyleSetBorderColorHex(_handle, hexRgb);
        return this;
    }

    public LvStyle SetBgOpa(LvOpa opa)
    {
        ThrowIfDisposed();
        LvNative.StyleSetBgOpa(_handle, (byte)opa);
        return this;
    }

    public LvStyle SetBgOpa(byte opa)
    {
        ThrowIfDisposed();
        LvNative.StyleSetBgOpa(_handle, opa);
        return this;
    }

    public LvStyle SetRadius(int radius)
    {
        ThrowIfDisposed();
        LvNative.StyleSetRadius(_handle, radius);
        return this;
    }

    public LvStyle SetBorderWidth(int width)
    {
        ThrowIfDisposed();
        LvNative.StyleSetBorderWidth(_handle, width);
        return this;
    }

    public LvStyle SetPadAll(int pad)
    {
        ThrowIfDisposed();
        LvNative.StyleSetPadAll(_handle, pad);
        return this;
    }

    public LvStyle SetPadRow(int pad)
    {
        ThrowIfDisposed();
        LvNative.StyleSetPadRow(_handle, pad);
        return this;
    }

    public LvStyle SetPadColumn(int pad)
    {
        ThrowIfDisposed();
        LvNative.StyleSetPadColumn(_handle, pad);
        return this;
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_handle == 0, this);
    }

    public void Dispose()
    {
        nint h = Interlocked.Exchange(ref _handle, 0);
        if (h != 0)
        {
            LvNative.StyleDelete(h);
        }
    }
}
