// Given an integer array input1 and an integer input2, return true if nums has a good sub array, or false otherwise.
// A good sub array is a contiguous sub array of size at least two whose elements sum up to a multiple of input2.

// Time Complexity: O(n)
// Space Complexity: O(min(n, k))

namespace Whiteboard
{
    internal class ContiguousSubarraySum
    {
        public static bool Start(int[] input1, int input2)
        {
            if (input1 == null)
                return false;

            const int GOOD_SUBARRAY_LIMIT = 2;

            int sumOfRemainders = 0;

            // key: remainder, value: index
            // seed remainder 0 at index -1 so a good sub array can start at index 0
            var ramainderList = new Dictionary<int, int> { [0] = -1 };

            for (int i = 0; i < input1.Length; i++)
            {
                sumOfRemainders += input1[i];

                int remainder = sumOfRemainders % input2;

                // add the remainder to the dictionary if it doesn't exist yet
                if (!ramainderList.TryGetValue(remainder, out int value))
                {
                    ramainderList[remainder] = i;
                }
                else if (i - value >= GOOD_SUBARRAY_LIMIT)
                {
                    return true;
                }
            }

            return false;
        }
    }
}