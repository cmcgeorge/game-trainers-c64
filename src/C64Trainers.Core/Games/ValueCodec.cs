namespace C64Trainers.Core.Games;

/// <summary>
/// Converts between a number and the way a game stores it. C64 games rarely store a score as a plain integer:
/// the forms here are packed decimal and 16-bit words in both byte orders, and one digit per byte, either as a
/// number or as the character that prints it.
/// </summary>
public abstract class ValueCodec
{
    /// <summary>Bytes occupied in memory.</summary>
    public abstract int Length { get; }

    /// <summary>Largest number the storage can hold.</summary>
    public abstract long Capacity { get; }

    /// <summary>Reads a value, or null when the bytes are not a valid number in this format.</summary>
    public abstract long? Decode(ReadOnlySpan<byte> bytes);

    /// <summary>Produces the bytes for <paramref name="value"/>.</summary>
    public byte[] Encode(long value)
    {
        if (value < 0 || value > Capacity) throw new ArgumentOutOfRangeException(nameof(value));
        var bytes = new byte[Length];
        EncodeCore(value, bytes);
        return bytes;
    }

    /// <summary>Writes a value already known to be in range.</summary>
    protected abstract void EncodeCore(long value, Span<byte> bytes);

    /// <summary>One unsigned byte.</summary>
    public static ValueCodec Byte { get; } = new BinaryCodec(1);

    /// <summary>A 16-bit value, low byte first, as the 6502 stores addresses.</summary>
    public static ValueCodec Word { get; } = new BinaryCodec(2);

    /// <summary>A 16-bit value, high byte first, as some games keep their numbers.</summary>
    public static ValueCodec WordHighFirst { get; } = new BinaryCodec(2, highFirst: true);

    /// <summary>Packed decimal with the most significant pair of digits first.</summary>
    public static ValueCodec BcdHighFirst(int bytes) => new BcdCodec(bytes, highFirst: true);

    /// <summary>Packed decimal with the least significant pair of digits first.</summary>
    public static ValueCodec BcdLowFirst(int bytes) => new BcdCodec(bytes, highFirst: false);

    /// <summary>One decimal digit (0-9) per byte, most significant first.</summary>
    public static ValueCodec Digits(int count) => new DigitCodec(count, 0);

    /// <summary>One decimal digit per byte, held as its character code ('0' is $30), most significant first.</summary>
    public static ValueCodec CharDigits(int count) => new DigitCodec(count, (byte)'0');

    private sealed class BinaryCodec(int length, bool highFirst = false) : ValueCodec
    {
        public override int Length => length;
        public override long Capacity => (1L << (8 * length)) - 1;

        public override long? Decode(ReadOnlySpan<byte> bytes)
        {
            long value = 0;
            for (int i = length - 1; i >= 0; i--) value = value << 8 | bytes[highFirst ? length - 1 - i : i];
            return value;
        }

        protected override void EncodeCore(long value, Span<byte> bytes)
        {
            for (int i = 0; i < length; i++, value >>= 8) bytes[highFirst ? length - 1 - i : i] = (byte)value;
        }
    }

    private sealed class BcdCodec(int length, bool highFirst) : ValueCodec
    {
        public override int Length => length;
        public override long Capacity => (long)Math.Pow(100, length) - 1;

        public override long? Decode(ReadOnlySpan<byte> bytes)
        {
            long value = 0;
            for (int i = 0; i < length; i++)
            {
                int b = bytes[highFirst ? i : length - 1 - i], high = b >> 4, low = b & 15;
                if (high > 9 || low > 9) return null;
                value = value * 100 + high * 10 + low;
            }
            return value;
        }

        protected override void EncodeCore(long value, Span<byte> bytes)
        {
            for (int i = length - 1; i >= 0; i--, value /= 100)
            {
                int pair = (int)(value % 100);
                bytes[highFirst ? i : length - 1 - i] = (byte)(pair / 10 << 4 | pair % 10);
            }
        }
    }

    private sealed class DigitCodec(int length, byte zero) : ValueCodec
    {
        public override int Length => length;
        public override long Capacity => (long)Math.Pow(10, length) - 1;

        public override long? Decode(ReadOnlySpan<byte> bytes)
        {
            long value = 0;
            for (int i = 0; i < length; i++)
            {
                int digit = bytes[i] - zero;
                if (digit is < 0 or > 9) return null;
                value = value * 10 + digit;
            }
            return value;
        }

        protected override void EncodeCore(long value, Span<byte> bytes)
        {
            for (int i = length - 1; i >= 0; i--, value /= 10) bytes[i] = (byte)(zero + value % 10);
        }
    }
}
