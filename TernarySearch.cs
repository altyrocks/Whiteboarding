
namespace Whiteboard
{
    internal class TernarySearch
    {
        public static bool Start(int[] input, int value)
        {
            var left = 0;
            var right = input.Length - 1;

            while (left <= right)
            {
                var mid1 = left + (right - left) / 3;
                var mid2 = right - (right - left) / 3;

                if (value == input[mid1] || value == input[mid2]) 
                    return true;

                if (value > input[mid2])
                    left = mid2 + 1;
                else if (value < input[mid1])
                    right = mid1 - 1;
                else
                {
                    left = mid1 + 1;
                    right = mid2 - 1;
                }
            }

            return false;
        }
    }
}