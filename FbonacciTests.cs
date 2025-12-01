using FluentAssertions;

namespace TDD_Fibonacci;

public class FibonacciTests
{
    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(3, 2)]
    [InlineData(4, 3)]
    [InlineData(5, 5)]
    [InlineData(6, 8)]
    [InlineData(7, 13)]
    [InlineData(8, 21)]
    [InlineData(9, 34)]
    [InlineData(10, 55)]
    [InlineData(11, 89)]
    [InlineData(12, 144)]
    [InlineData(13, 233)]
    [InlineData(14, 377)]
    [InlineData(15, 610)]
    [InlineData(16, 987)]
    [InlineData(17, 1597)]
    [InlineData(18, 2584)]
    [InlineData(19, 4181)]
    [InlineData(20, 6765)]
    public void FibonacciPosition(int testPosition, long expected)
    {
        var fibonacci = new Fibonacci();

        var actual = fibonacci.Calculate(testPosition);
        
        actual.Should().Be(expected);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(3, 2)]
    [InlineData(4, 3)]
    [InlineData(5, 5)]
    [InlineData(6, 8)]
    [InlineData(7, 13)]
    [InlineData(8, 21)]
    [InlineData(9, 34)]
    [InlineData(10, 55)]
    [InlineData(11, 89)]
    [InlineData(12, 144)]
    [InlineData(13, 233)]
    [InlineData(14, 377)]
    [InlineData(15, 610)]
    [InlineData(16, 987)]
    [InlineData(17, 1597)]
    [InlineData(18, 2584)]
    [InlineData(19, 4181)]
    [InlineData(20, 6765)]
    public void FibonacciWithListForPosition(int testPosition, long expected)
    {
        var fibonacci = new Fibonacci();

        var actual = fibonacci.CalculateWithList(testPosition);
        
        actual.Should().Be(expected);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(3, 2)]
    [InlineData(4, 3)]
    [InlineData(5, 5)]
    [InlineData(6, 8)]
    [InlineData(7, 13)]
    [InlineData(8, 21)]
    [InlineData(9, 34)]
    [InlineData(10, 55)]
    [InlineData(11, 89)]
    [InlineData(12, 144)]
    [InlineData(13, 233)]
    [InlineData(14, 377)]
    [InlineData(15, 610)]
    [InlineData(16, 987)]
    [InlineData(17, 1597)]
    [InlineData(18, 2584)]
    [InlineData(19, 4181)]
    [InlineData(20, 6765)]
    public void FibonacciRecursivelyForPosition(int testPosition, long expected)
    {
        var fibonacci = new Fibonacci();

        var actual = fibonacci.CalculateRecursively(testPosition);
        
        actual.Should().Be(expected);
    }
}
