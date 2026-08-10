// this program tries to find the target number by adding two numbers in the array.
// It uses two pointers, one starting at the beginning of the array and the other starting at the end.
// If the sum of the two numbers is equal to the target, it returns the pair.
// If the sum is less than the target, it moves the left pointer to increase the sum.
// If the sum is greater than the target, it moves the right pointer to decrease the sum.
// This process continues until a pair is found or the pointers meet.

namespace Whiteboard
{
    internal class TwoPointersOppositeDirection
    {
        public static string Start(int[] array, int target)
        {
            int left = 0;
            int right = array.Length - 1;

            while (left < right)
            {
                int currentSum = array[left] + array[right];

                if (currentSum == target)
                {
                    return $"[{array[left]}, {array[right]}]";
                }
                else if (currentSum < target)
                {
                    left++; // move left pointer to increase sum
                }
                else
                {
                    right--; // move right pointer to decrease sum
                }
            }

            return "No pair found";
        }
    }
}