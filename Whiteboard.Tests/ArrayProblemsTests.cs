using Whiteboard;

namespace Whiteboard.Tests;

public class ArrayProblemsTests
{
    [Theory]
    [InlineData(new[] { 7, 1, 2, 3, 9 }, 28)]
    [InlineData(new[] { 1, 8, 6, 2, 5, 4, 8, 3, 7 }, 49)]
    [InlineData(new[] { 1, 1 }, 1)]
    [InlineData(new[] { 5 }, 0)]
    public void ContainerWithMostWater_ReturnsMaxArea(int[] input, int expected) =>
        Assert.Equal(expected, ContainerWithMostWater.Start(input));

    [Theory]
    [InlineData(new[] { 0, 1, 0, 3, 12 }, "1, 3, 12, 0, 0")]
    [InlineData(new[] { 0, 0, 0 }, "0, 0, 0")]
    [InlineData(new[] { 1, 2, 3 }, "1, 2, 3")]
    [InlineData(new int[0], "")]
    public void MoveZerosToEnd_KeepsOrderAndMovesZeros(int[] input, string expected) =>
        Assert.Equal(expected, MoveZerosToEnd.Start([.. input]));

    [Theory]
    [InlineData(new[] { 0, 0, 1, 1, 1, 2, 3, 3, 4 }, "[0, 1, 2, 3, 4]")]
    [InlineData(new[] { 1, 1, 1 }, "[1]")]
    [InlineData(new[] { 1, 2, 3 }, "[1, 2, 3]")]
    public void TwoPointerSameDirection_RemovesDuplicatesFromSortedList(int[] input, string expected) =>
        Assert.Equal(expected, TwoPointerSameDirection.Start([.. input]));

    [Theory]
    [InlineData(new[] { 0, 0, 1, 1, 1, 2, 3, 3, 4 }, "[0, 1, 2, 3, 4]")]
    [InlineData(new[] { 1, 1, 1 }, "[1]")]
    [InlineData(new int[0], "[]")]
    public void TwoPointerSameDirectionOneLine_RemovesDuplicates(int[] input, string expected) =>
        Assert.Equal(expected, TwoPointerSameDirectionOneLine.Start([.. input]));

    [Theory]
    [InlineData(new[] { 1, 2, 3, 4, 6 }, 6, "[2, 4]")]
    [InlineData(new[] { 1, 2, 3, 4, 6 }, 10, "[4, 6]")]
    [InlineData(new[] { 1, 2, 3, 4, 6 }, 3, "[1, 2]")]
    [InlineData(new[] { 1, 2, 3, 4, 6 }, 100, "No pair found")]
    [InlineData(new[] { 5 }, 10, "No pair found")]
    public void TwoPointersOppositeDirection_FindsPairInSortedArray(int[] input, int target, string expected) =>
        Assert.Equal(expected, TwoPointersOppositeDirection.Start(input, target));

    [Theory]
    [InlineData(new[] { 1, 2, 3 }, 3, 2)]
    [InlineData(new[] { 1, 1, 1 }, 2, 2)]
    [InlineData(new[] { 1, -1, 0 }, 0, 3)]
    [InlineData(new[] { 1, 2, 3 }, 7, 0)]
    public void PrefixSum_CountsSubarraysWithSum(int[] input, int k, int expected) =>
        Assert.Equal(expected, PrefixSum.Start(input, k));

    [Theory]
    [InlineData(new[] { 1, 2, 3, 5 }, 4)]
    [InlineData(new[] { 5, 3, 1, 2 }, 4)] // unsorted input
    [InlineData(new[] { 2, 4 }, 3)]
    public void MissingNumber_FindsGap(int[] input, int expected) =>
        Assert.Equal(expected, MissingNumber.Start(input));

    [Theory]
    [InlineData(new[] { 1, 2, 3, 4 })]
    [InlineData(new[] { 7 })]
    [InlineData(new int[0])]
    public void MissingNumber_NoGap_ReturnsMinusOne(int[] input) =>
        Assert.Equal(-1, MissingNumber.Start(input));

    [Theory]
    [InlineData(new[] { 1, 2, 2, 3, 4, 4 }, "2, 4")]
    [InlineData(new[] { 1, 1, 1 }, "1")]
    [InlineData(new[] { 1, 2, 3 }, "")]
    public void FindDuplicates_ListsEachDuplicateOnce(int[] input, string expected) =>
        Assert.Equal(expected, FindDuplicates.Start(input));

    [Theory]
    [InlineData(new[] { 1, 3, 7, 9, 2 }, 11, "2, 9")]
    [InlineData(new[] { 3, 3 }, 6, "3, 3")]
    [InlineData(new[] { 1, 2, 3 }, 100, "Not Found")]
    public void TwoSum_FindsPair(int[] input, int target, string expected) =>
        Assert.Equal(expected, TwoSum.Start(input, target));

    [Theory]
    [InlineData(new[] { 1, 2, 3, 4, 5 }, 5)]
    [InlineData(new[] { 5, 9, 2 }, 9)]
    [InlineData(new[] { -3, -1, -7 }, -1)]
    [InlineData(new[] { -5 }, -5)]
    public void FindMaximumNumber_ReturnsLargest(int[] input, int expected) =>
        Assert.Equal(expected, FindMaximumNumber.Start(input));

    [Theory]
    [InlineData(new[] { 23, 2, 4, 6, 7 }, 6, true)]
    [InlineData(new[] { 23, 2, 6, 4, 7 }, 6, true)]  // whole array sums to 42
    [InlineData(new[] { 23, 2, 6, 4, 7 }, 13, false)]
    [InlineData(new[] { 23, 2, 4, 7 }, 6, true)]
    [InlineData(new[] { 2, 4 }, 6, true)]            // subarray starting at index 0
    [InlineData(new[] { 0, 0 }, 1, true)]
    [InlineData(new[] { 6 }, 6, false)]              // needs at least two elements
    [InlineData(new[] { 1, 2, 12 }, 6, false)]
    public void ContiguousSubarraySum_DetectsGoodSubarray(int[] input, int k, bool expected) =>
        Assert.Equal(expected, ContiguousSubarraySum.Start(input, k));

    [Theory]
    [InlineData(new[] { 0, 1, 0, 2, 1, 0, 1, 3, 2, 1, 2, 1 }, 6)]
    [InlineData(new[] { 4, 2, 0, 3, 2, 5 }, 9)]
    [InlineData(new[] { 1, 2, 3 }, 0)]
    [InlineData(new int[0], 0)]
    public void TrappingRainWater_ComputesTrappedWater(int[] input, int expected) =>
        Assert.Equal(expected, TrappingRainWater.Start(input));
}
