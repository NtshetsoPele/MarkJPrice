using static System.Console;
using System.Numerics;

WriteHeader();
WriteNumbers();

return;

static void WriteHeader()
{
    const int dashCount = 110;
    var horizontalLine = new string('-', dashCount);

    WriteLine(horizontalLine);
    WriteLine("{0, -8} {1, -19} {2, 40} {3, 40}", "Type", "Bytes(s) of memory", "Min", "Max");
    WriteLine(horizontalLine);
}

static void WriteNumbers()
{
    Print<sbyte>();
    Print<byte>();
    Print<short>();
    Print<ushort>();
    Print<int>();
    Print<uint>();
    Print<long>();
    Print<ulong>();
    Print<Int128>();
    Print<UInt128>();
    Print<Half>();
    Print<float>();
    Print<double>();
    Print<decimal>();
}

static void Print<TNumber>() where TNumber : unmanaged, IMinMaxValue<TNumber>
{
    unsafe
    {
        WriteLine($"{typeof(TNumber).Name, -8} {sizeof(TNumber), -19} {TNumber.MinValue, 40} {TNumber.MaxValue, 40}");
    }
}