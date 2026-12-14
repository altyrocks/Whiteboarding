using Whiteboard;

namespace Whiteboard.Tests;

public class MathProblemsTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(5, 120)]
    [InlineData(6, 720)]
    [InlineData(10, 3628800)]
    public void Factorial_ComputesFactorial(int input, int expected) =>
        Assert.Equal(expected, Factorial.Start(input));

    [Fact]
    public void FizzBuzz_Fifteen() =>
        Assert.Equal(
            "1, 2, Fizz, 4, Buzz, Fizz, 7, 8, Fizz, Buzz, 11, Fizz, 13, 14, FizzBuzz",
            FizzBuzz.Start(15));

    [Theory]
    [InlineData(1, "1")]
    [InlineData(3, "1, 2, Fizz")]
    [InlineData(0, "")]
    public void FizzBuzz_SmallInputs(int input, string expected) =>
        Assert.Equal(expected, FizzBuzz.Start(input));

    [Theory]
    [InlineData(5, 15, 4)]
    [InlineData(1, 3, 1)]
    [InlineData(1, 2, 0)]
    [InlineData(0, 0, 1)]
    [InlineData(-3, 3, 3)]
    [InlineData(10, 5, 0)]
    public void DivisibleByThree_CountsInclusiveRange(int start, int end, int expected) =>
        Assert.Equal(expected, DivisibleByThree.Start(start, end));
}
