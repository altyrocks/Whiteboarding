using System.Text;

// You are given a string input1 and an integer input2.
// Write a function to remove a number (input2) of adjacent duplicates from input1 where the adjacent characters are equal.

// Time Complexity: O(n)
// Space Complexity: O(n)

namespace Whiteboard
{
    internal class RemoveAdjacentDuplicates
    {
        public static string Start(string input1, int input2)
        {
            // Initialize stack to keep track of characters and their counts
            var stack = new Stack<(char character, int count)>();

            foreach (char character in input1)
            {
                if (stack.Count > 0 && stack.Peek().character == character)
                {
                    // Increment the count of the top element
                    // Must pop and push since tuples are immutable
                    // Can't directly modify the count inside the stack
                    var top = stack.Pop();
                    top.count++;
                    stack.Push(top);
                }
                else
                {
                    // push new character with count 1 onto the stack
                    stack.Push((character, 1));
                }

                // If count reaches input2 value, remove it
                if (stack.Peek().count == input2)
                {
                    stack.Pop();
                }
            }

            // Reconstruct the string from the stack
            var result = new StringBuilder();

            foreach (var (character, count) in stack)
            {
                result.Insert(0, new string(character, count));
            }

            return result.ToString();
        }
    }
}