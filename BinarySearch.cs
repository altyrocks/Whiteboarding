namespace Whiteboard
{
    internal class BinarySearch
    {
        public static bool Start(int[] input, int value)
        {
            var left = 0;
            var right = input.Length - 1;

            while (left <= right)
            {
                var mid = left + (right - left) / 2;

                if (value == input[mid])
                    return true;
                else if (value < input[mid])
                    right = mid - 1;
                else if (value > input[mid])
                    left = mid + 1;
            }

            return false;
        }
    }
}