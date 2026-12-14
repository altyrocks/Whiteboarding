using Whiteboard;

namespace Whiteboard.Tests;

public class StringProblemsTests
{
    [Theory]
    [InlineData("This is a string", "gnirts a si sihT")]
    [InlineData("a", "a")]
    [InlineData("", "")]
    public void ReverseString_ReversesCharacters(string input, string expected) =>
        Assert.Equal(expected, ReverseString.Start(input));

    [Theory]
    [InlineData("racecar", true)]
    [InlineData("abba", true)]
    [InlineData("a", true)]
    [InlineData("", true)]
    [InlineData("hello", false)]
    [InlineData("Racecar", false)] // case-sensitive
    public void Palindrome1_DetectsPalindromes(string input, bool expected) =>
        Assert.Equal(expected, Palindrome1.Start(input));

    [Theory]
    [InlineData("racecar", true)]
    [InlineData("abba", true)]
    [InlineData("a", true)]
    [InlineData("", true)]
    [InlineData("hello", false)]
    [InlineData("abca", false)]
    public void Palindrome2_DetectsPalindromes(string input, bool expected) =>
        Assert.Equal(expected, Palindrome2.Start(input));

    [Theory]
    [InlineData("listen", "silent", true)]
    [InlineData("abc", "cab", true)]
    [InlineData("", "", true)]
    [InlineData("abc", "abd", false)]
    [InlineData("abc", "abcc", false)]
    [InlineData("aab", "abb", false)]
    public void Permutations_DetectsAnagrams(string a, string b, bool expected) =>
        Assert.Equal(expected, Permutations.Start(a, b));

    [Theory]
    [InlineData("This is a string", "string a is This")]
    [InlineData("hello", "hello")]
    [InlineData("one two", "two one")]
    public void ReverseWords_ReversesWordOrder(string input, string expected) =>
        Assert.Equal(expected, ReverseWords.Start(input));

    [Theory]
    [InlineData("This is a string", "Thisisastring")]
    [InlineData("  lead and trail  ", "leadandtrail")]
    [InlineData("nospaces", "nospaces")]
    [InlineData("", "")]
    public void RemoveSpaces_RemovesAllSpaces(string input, string expected) =>
        Assert.Equal(expected, RemoveSpaces.Start(input));

    [Theory]
    [InlineData("abcdef", true)]
    [InlineData("", true)]
    [InlineData("This is a string", false)]
    [InlineData("aA", true)] // case-sensitive
    public void UniqueString_ChecksAllCharactersAreDistinct(string input, bool expected) =>
        Assert.Equal(expected, UniqueString.Start(input));

    [Theory]
    [InlineData("This is a string", "is", true)]
    [InlineData("This is a string", "string", true)]
    [InlineData("This is a string", "", true)]
    [InlineData("This is a string", "xyz", false)]
    [InlineData("abc", "abcd", false)]
    public void FindSubstring_FindsValue(string input, string value, bool expected) =>
        Assert.Equal(expected, FindSubstring.Start(input, value));

    [Theory]
    [InlineData("pbbcggttciiippooaais", 2, "ps")]
    [InlineData("deeedbbcccbdaa", 3, "aa")]
    [InlineData("abcd", 2, "abcd")]
    [InlineData("abbaca", 2, "ca")]
    [InlineData("", 2, "")]
    public void RemoveAdjacentDuplicates_RemovesRunsOfK(string input, int k, string expected) =>
        Assert.Equal(expected, RemoveAdjacentDuplicates.Start(input, k));

    [Theory]
    [InlineData("babad", new[] { "bab", "aba" })]
    [InlineData("cbbd", new[] { "bb" })]
    [InlineData("a", new[] { "a" })]
    [InlineData("forgeeksskeegfor", new[] { "geeksskeeg" })]
    [InlineData("racecar", new[] { "racecar" })]
    public void LongestPalindromicSubstring_FindsLongest(string input, string[] acceptable) =>
        Assert.Contains(LongestPalindromicSubstring.Start(input), acceptable);

    [Fact]
    public void LongestPalindromicSubstring_EmptyInput_ReturnsEmpty() =>
        Assert.Equal("", LongestPalindromicSubstring.Start(""));

    [Theory]
    [InlineData("ab#z", "ac#z", true)]
    [InlineData("ab##", "c#d#", true)]
    [InlineData("a#c", "b", false)]
    [InlineData("a##c", "#a#c", true)]
    [InlineData("abc", "abc", true)]
    [InlineData("abc", "abd", false)]
    [InlineData("###", "", true)]
    public void RemoveStringCharacters_ComparesAfterBackspaces(string a, string b, bool expected) =>
        Assert.Equal(expected, RemoveStringCharacters.Start(a, b));
}
