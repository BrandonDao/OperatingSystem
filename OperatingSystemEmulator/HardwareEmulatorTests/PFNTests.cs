using HardwareEmulator.Utility;

namespace HardwareEmulatorTests;

public class PFNTests
{
    // ---------------------------------------------------------------
    // PFN -> integral type (implicit conversions)
    // ---------------------------------------------------------------
 
    [Theory]
    [InlineData((ushort)0)]
    [InlineData((ushort)1)]
    [InlineData(ushort.MaxValue)]
    public void ImplicitConversion_ToUshort_PreservesValue(ushort value)
    {
        PFN pfn = (PFN)value;
        ushort result = pfn;
        Assert.Equal(value, result);
    }
 
    [Theory]
    [InlineData(0u)]
    [InlineData(1u)]
    [InlineData((uint)ushort.MaxValue)]
    public void ImplicitConversion_ToUint_PreservesValue(uint value)
    {
        PFN pfn = (PFN)value;
        uint result = pfn;
        Assert.Equal(value, result);
    }
 
    [Theory]
    [InlineData(0ul)]
    [InlineData(1ul)]
    [InlineData((ulong)ushort.MaxValue)]
    public void ImplicitConversion_ToUlong_PreservesValue(ulong value)
    {
        PFN pfn = (PFN)value;
        ulong result = pfn;
        Assert.Equal(value, result);
    }
 
    // ---------------------------------------------------------------
    // integral type -> PFN (explicit conversions), round trip
    // ---------------------------------------------------------------
 
    [Theory]
    [InlineData((ushort)0)]
    [InlineData((ushort)1)]
    [InlineData(ushort.MaxValue)]
    public void ExplicitConversion_FromUshort_RoundTrips(ushort value)
    {
        PFN pfn = (PFN)value;
        Assert.Equal(value, (ushort)pfn);
    }
 
    [Theory]
    [InlineData(0u)]
    [InlineData(1u)]
    [InlineData((uint)ushort.MaxValue)]
    public void ExplicitConversion_FromUint_RoundTrips(uint value)
    {
        PFN pfn = (PFN)value;
        Assert.Equal(value, (uint)pfn);
    }
 
    [Fact]
    public void ExplicitConversion_FromUint_AboveMax_Throws()
    {
        uint value = (uint)ushort.MaxValue + 1;
        Assert.Throws<ArgumentOutOfRangeException>(() => (PFN)value);
    }
 
    [Theory]
    [InlineData(0ul)]
    [InlineData(1ul)]
    [InlineData((ulong)ushort.MaxValue)]
    public void ExplicitConversion_FromUlong_RoundTrips(ulong value)
    {
        PFN pfn = (PFN)value;
        Assert.Equal(value, (ulong)pfn);
    }
 
    [Fact]
    public void ExplicitConversion_FromUlong_AboveMax_Throws()
    {
        ulong value = (ulong)ushort.MaxValue + 1;
        Assert.Throws<ArgumentOutOfRangeException>(() => (PFN)value);
    }
 
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData((int)ushort.MaxValue)]
    public void ExplicitConversion_FromInt_RoundTrips(int value)
    {
        PFN pfn = (PFN)value;
        Assert.Equal((ushort)value, (ushort)pfn);
    }
 
    [Fact]
    public void ExplicitConversion_FromInt_Negative_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => (PFN)(-1));
    }
 
    [Fact]
    public void ExplicitConversion_FromInt_AboveMax_Throws()
    {
        int value = ushort.MaxValue + 1;
        Assert.Throws<ArgumentOutOfRangeException>(() => (PFN)value);
    }
 
    [Theory]
    [InlineData(0L)]
    [InlineData(1L)]
    [InlineData((long)ushort.MaxValue)]
    public void ExplicitConversion_FromLong_RoundTrips(long value)
    {
        PFN pfn = (PFN)value;
        Assert.Equal((ushort)value, (ushort)pfn);
    }

    [Fact]
    public void ExplicitConversion_FromLong_Negative_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => (PFN)(-1L));
    }
 
    [Fact]
    public void ExplicitConversion_FromLong_AboveMax_Throws()
    {
        long value = (long)ushort.MaxValue + 1;
        Assert.Throws<ArgumentOutOfRangeException>(() => (PFN)value);
    }
}