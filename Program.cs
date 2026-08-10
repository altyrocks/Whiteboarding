
using Whiteboard;
using Whiteboard.TotalArea;

List<Shape> shapes =
[
    new Circle(5),
    new Square(4),
    new Rectangle(3, 6)
];

Console.WriteLine("1.) Reverse a string: " + ReverseString.Start("This is a string"));
Console.WriteLine("2.) Is this a palindrome?: " + Palindrome1.Start("racecar"));
Console.WriteLine("3.) Is this a palindrome?: " + Palindrome2.Start("racecar"));
Console.WriteLine("4.) Are these words permutations?: " + Permutations.Start("listen", "silent"));
Console.WriteLine("5.) Reverse words in a string: " + ReverseWords.Start("This is a string"));
Console.WriteLine("6.) Container with most water: " + ContainerWithMostWater.Start([7, 1, 2, 3, 9]));
Console.WriteLine("7.) Binary search: " + BinarySearch.Start([1, 2, 3, 4, 5, 6], 5));
Console.WriteLine("8.) Ternary search: " + TernarySearch.Start([1, 2, 3, 4, 5, 6], 5));
Console.WriteLine("9.) Remove spaces in a string: " + RemoveSpaces.Start("This is a string"));
Console.WriteLine("10.) Is this a unique string?: " + UniqueString.Start("This is a string"));
Console.WriteLine("11.) Find substring: " + FindSubstring.Start("This is a string", "is"));
Console.WriteLine("12.) Factorial: " + Factorial.Start(6));
Console.WriteLine("13.) Linear search: " + LinearSearch.Start([1, 2, 3, 4, 5, 6], 5));
Console.WriteLine("14.) Move zeros to end of array: " + MoveZerosToEnd.Start([0, 1, 0, 3, 12]));
Console.WriteLine("15.) FizzBuzz: " + FizzBuzz.Start(15));

Console.WriteLine("16.) Remove duplicates in array: " + TwoPointerSameDirection.Start([0, 0, 1, 1, 1, 2, 3, 3, 4]));
Console.WriteLine("17.) Remove duplicates in array: " + TwoPointerSameDirectionOneLine.Start([0, 0, 1, 1, 1, 2, 3, 3, 4]));
Console.WriteLine("18.) Find two numbers that add to target: " + TwoPointersOppositeDirection.Start([1, 2, 3, 4, 6], 6));
Console.WriteLine("19.) Find count of subarrays: " + PrefixSum.Start([1, 2, 3], 3));
Console.WriteLine("20.) Find missing number: " + MissingNumber.Start([1, 2, 3, 5]));
Console.WriteLine("21.) Find duplicates: " + FindDuplicates.Start([1, 2, 2, 3, 4, 4]));
Console.WriteLine("22.) TwoSum: " + TwoSum.Start([1, 3, 7, 9, 2], 11));
Console.WriteLine("23.) Divisible by three: " + DivisibleByThree.Start(5, 15));
Console.WriteLine("24.) Find maximum number: " + FindMaximumNumber.Start([1, 2, 3, 4, 5]));
Console.WriteLine("25.) Remove adjacent duplicates in a string: " + RemoveAdjacentDuplicates.Start("pbbcggttciiippooaais", 2));
Console.WriteLine("26.) Is this a good subarray?: " + ContiguousSubarraySum.Start([23, 2, 4, 7], 6));
Console.WriteLine("27.) Longest palindromic substring: " + LongestPalindromicSubstring.Start("cbbd"));
Console.WriteLine("28.) Trapping rain water: " + TrappingRainWater.Start([0, 1, 0, 2, 1, 0, 1, 3, 2, 1, 2, 1]));
Console.WriteLine("29.) Remove characters in string: " + RemoveStringCharacters.Start("ab#z", "ac#z"));
Console.WriteLine("30.) Total area of Circle, Rectangle, and Triangle: " + ShapeUtility.GetTotalArea(shapes));