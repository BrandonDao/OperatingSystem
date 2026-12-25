using PrototypeOS;

namespace PrototypeOSTests;

public class PIDTests
{
    [Fact]
    public void Increment_ReturnsTheNextPID()
    {
        PID pid = (PID)0;
        pid++;
        pid++;

        Assert.Equal(2, (ushort)pid);
    }

    [Fact]
    public void PostIncrement_ReturnsTheOriginalPID()
    {
        PID next = (PID)7;
        PID assigned = next++;

        Assert.Equal(7, (ushort)assigned);
        Assert.Equal(8, (ushort)next);
    }

    [Fact]
    public void ToString_IsTheNumber() => Assert.Equal("42", ((PID)42).ToString());
}
