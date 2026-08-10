// This code is for a two pointer same direction approach to remove duplicates from a sorted array
// The function takes a list of integers as input and modifies it in place to remove duplicates

namespace Whiteboard
{
    internal class TwoPointerSameDirection
    {
        public static string Start(List<int> input)
        {
            var i = 0;

            for (var j = 1; j < input.Count; j++)
            {
                if (input[i] != input[j])
                {
                    i++;
                    input[i] = input[j];
                }
            }

            return $"[{string.Join(", ", input.Take(i + 1))}]";
        }
    }
}