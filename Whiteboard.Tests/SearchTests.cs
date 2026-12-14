using Whiteboard;

namespace Whiteboard.Tests;

public class SearchTests
{
    private static readonly int[] Sorted = [1, 2, 3, 4, 5, 6];

    public static TheoryData<int> AllValues() => new(Sorted);

    [Theory]
    [MemberData(nameof(AllValues))]
    public void BinarySearch_FindsEveryElement(int value) =>
        Assert.True(BinarySearch.Start(Sorted, value));

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    [InlineData(-5)]
    public void BinarySearch_ReturnsFalseForMissingValue(int value) =>
        Assert.False(BinarySearch.Start(Sorted, value));

    [Fact]
    public void BinarySearch_EmptyArray_ReturnsFalse() =>
        Assert.False(BinarySearch.Start([], 1));

    [Theory]
    [MemberData(nameof(AllValues))]
    public void TernarySearch_FindsEveryElement(int value) =>
        Assert.True(TernarySearch.Start(Sorted, value));

    [Fact]
    public void TernarySearch_FindsEveryElementInLargerArray()
    {
        var input = Enumerable.Range(0, 50).Select(i => i * 2).ToArray();
        foreach (var v in input)
            Assert.True(TernarySearch.Start(input, v), $"Expected to find {v}");
        foreach (var v in input)
            Assert.False(TernarySearch.Start(input, v + 1), $"Did not expect to find {v + 1}");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public void TernarySearch_ReturnsFalseForMissingValue(int value) =>
        Assert.False(TernarySearch.Start(Sorted, value));

    [Fact]
    public void TernarySearch_EmptyArray_ReturnsFalse() =>
        Assert.False(TernarySearch.Start([], 1));

    [Theory]
    [InlineData(new[] { 1, 2, 3, 4, 5, 6 }, 5, true)]
    [InlineData(new[] { 9, 3, 7 }, 7, true)] // unsorted is fine
    [InlineData(new[] { 1, 2, 3 }, 4, false)]
    [InlineData(new int[0], 1, false)]
    public void LinearSearch_FindsValue(int[] input, int value, bool expected) =>
        Assert.Equal(expected, LinearSearch.Start(input, value));
}
