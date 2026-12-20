using System.Buffers;
using System.Runtime.InteropServices;
using System.Text;

namespace NuttX.Lvgl.Interop;

internal static unsafe class Utf8StringHelper
{
    internal const int StackBufferLimit = 256;

    internal static void InvokeWithUtf8(nint handle, ReadOnlySpan<char> text, delegate*<nint, byte*, void> fn) =>
        InvokeCore(handle, text, 0, fn, null);

    internal static void InvokeWithUtf8AndUInt(
        nint handle,
        ReadOnlySpan<char> text,
        uint arg,
        delegate*<nint, byte*, uint, void> fn) =>
        InvokeCore(handle, text, arg, null, fn);

    private static void InvokeCore(
        nint handle,
        ReadOnlySpan<char> text,
        uint arg,
        delegate*<nint, byte*, void> fnNoArg,
        delegate*<nint, byte*, uint, void> fnWithArg)
    {
        int maxBytes = Encoding.UTF8.GetMaxByteCount(text.Length) + 1;
        if (maxBytes <= StackBufferLimit)
        {
            byte* stackBuf = stackalloc byte[maxBytes];
            int written = Encoding.UTF8.GetBytes(text, new Span<byte>(stackBuf, maxBytes - 1));
            stackBuf[written] = 0;
            Dispatch(handle, stackBuf, arg, fnNoArg, fnWithArg);
            return;
        }

        byte[] rented = ArrayPool<byte>.Shared.Rent(maxBytes);
        try
        {
            int written = Encoding.UTF8.GetBytes(text, rented.AsSpan(0, maxBytes - 1));
            rented[written] = 0;
            fixed (byte* ptr = rented)
            {
                Dispatch(handle, ptr, arg, fnNoArg, fnWithArg);
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(rented);
        }
    }

    private static void Dispatch(
        nint handle,
        byte* ptr,
        uint arg,
        delegate*<nint, byte*, void> fnNoArg,
        delegate*<nint, byte*, uint, void> fnWithArg)
    {
        if (fnNoArg != null)
        {
            fnNoArg(handle, ptr);
        }
        else
        {
            fnWithArg(handle, ptr, arg);
        }
    }

    internal static int InvokeWithTwoOptionalUtf8(
        string? first,
        string? second,
        delegate*<byte*, byte*, int> fn)
    {
        byte[]? firstRented = null;
        byte[]? secondRented = null;

        try
        {
            Span<byte> firstStack = stackalloc byte[StackBufferLimit];
            Span<byte> secondStack = stackalloc byte[StackBufferLimit];

            EncodeOptional(first, firstStack, out firstRented);
            EncodeOptional(second, secondStack, out secondRented);

            fixed (byte* firstStackPtr = firstStack)
            fixed (byte* secondStackPtr = secondStack)
            fixed (byte* firstHeapPtr = firstRented)
            fixed (byte* secondHeapPtr = secondRented)
            {
                byte* p1 = first is null ? null : (firstRented is null ? firstStackPtr : firstHeapPtr);
                byte* p2 = second is null ? null : (secondRented is null ? secondStackPtr : secondHeapPtr);
                return fn(p1, p2);
            }
        }
        finally
        {
            if (firstRented is not null)
            {
                ArrayPool<byte>.Shared.Return(firstRented);
            }

            if (secondRented is not null)
            {
                ArrayPool<byte>.Shared.Return(secondRented);
            }
        }
    }

    private static void EncodeOptional(string? value, Span<byte> stackBuf, out byte[]? rented)
    {
        rented = null;
        if (value is null)
        {
            return;
        }

        int maxBytes = Encoding.UTF8.GetMaxByteCount(value.Length) + 1;
        if (maxBytes <= stackBuf.Length)
        {
            EncodeToSpan(value, stackBuf);
        }
        else
        {
            rented = ArrayPool<byte>.Shared.Rent(maxBytes);
            EncodeToSpan(value, rented.AsSpan(0, maxBytes));
        }
    }

    internal static int EncodeToSpan(ReadOnlySpan<char> text, Span<byte> destination)
    {
        int written = Encoding.UTF8.GetBytes(text, destination[..^1]);
        destination[written] = 0;
        return written;
    }

    internal static string ReadUtf8(nint ptr)
    {
        return ptr == 0 ? string.Empty : (Marshal.PtrToStringUTF8(ptr) ?? string.Empty);
    }
}
