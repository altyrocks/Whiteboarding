# Whiteboarding

A collection of 30 classic whiteboard and coding-interview problems solved in C#. Each problem lives in its own class with a static `Start` method, and `Program.cs` runs every solution against a sample input and prints the result to the console.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Build and run

From the repository root:

```bash
dotnet build
dotnet run
```

You can also open `Whiteboard.sln` in Visual Studio 2022 (17.8 or later) and press F5.

The output is one numbered line per problem, for example:

```
1.) Reverse a string: gnirts a si sihT
2.) Is this a palindrome?: True
...
```

## Project layout

```
Whiteboard.sln / Whiteboard.csproj   .NET 8 console app
Program.cs                           Runs all 30 problems with sample inputs
<Problem>.cs                         One class per problem, entry point is Start(...)
TotalArea/                           Shape, Circle, Square, Rectangle, ShapeUtility
```

To try a problem with your own input, edit its line in `Program.cs`.

## Problems

| # | Problem | File | Approach |
|---|---------|------|----------|
| 1 | Reverse a string | `ReverseString.cs` | Built-in reverse |
| 2 | Is a string a palindrome? | `Palindrome1.cs` | Reverse and compare |
| 3 | Is a string a palindrome? | `Palindrome2.cs` | Two pointers from both ends |
| 4 | Are two words permutations of each other? | `Permutations.cs` | Sort characters and compare |
| 5 | Reverse the words in a string | `ReverseWords.cs` | Split and reverse |
| 6 | Container with most water | `ContainerWithMostWater.cs` | Two pointers, opposite direction |
| 7 | Binary search | `BinarySearch.cs` | Iterative binary search |
| 8 | Ternary search | `TernarySearch.cs` | Split range into thirds |
| 9 | Remove spaces from a string | `RemoveSpaces.cs` | String replace |
| 10 | Does a string have all unique characters? | `UniqueString.cs` | Compare length to distinct count |
| 11 | Find a substring | `FindSubstring.cs` | `string.Contains` |
| 12 | Factorial | `Factorial.cs` | Recursion |
| 13 | Linear search | `LinearSearch.cs` | Scan the array |
| 14 | Move zeros to the end of an array | `MoveZerosToEnd.cs` | Shift non-zeros forward, then fill zeros |
| 15 | FizzBuzz | `FizzBuzz.cs` | Modulo checks |
| 16 | Remove duplicates from a sorted array | `TwoPointerSameDirection.cs` | Two pointers, same direction |
| 17 | Remove duplicates from a sorted array (one line) | `TwoPointerSameDirectionOneLine.cs` | LINQ `Distinct` |
| 18 | Find two numbers that add to a target (sorted) | `TwoPointersOppositeDirection.cs` | Two pointers, opposite direction |
| 19 | Count subarrays that sum to a target | `PrefixSum.cs` | Prefix sums with a hash map |
| 20 | Find the missing number in a sequence | `MissingNumber.cs` | Sort and scan for a gap |
| 21 | Find duplicates in an array | `FindDuplicates.cs` | HashSet |
| 22 | Two Sum | `TwoSum.cs` | HashSet of complements |
| 23 | Count numbers in a range divisible by three | `DivisibleByThree.cs` | Loop with modulo |
| 24 | Find the maximum number | `FindMaximumNumber.cs` | Single pass |
| 25 | Remove k adjacent duplicates from a string | `RemoveAdjacentDuplicates.cs` | Stack of (char, count) |
| 26 | Continuous subarray sum (multiple of k) | `ContiguousSubarraySum.cs` | Prefix sum remainders |
| 27 | Longest palindromic substring | `LongestPalindromicSubstring.cs` | Expand around center |
| 28 | Trapping rain water | `TrappingRainWater.cs` | Two pointers with running max |
| 29 | Compare strings with backspaces (`#`) | `RemoveStringCharacters.cs` | Two pointers from the end |
| 30 | Total area of a list of shapes | `TotalArea/` | Abstract `Shape` with polymorphic `GetArea()` |
