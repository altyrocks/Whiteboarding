namespace Whiteboard
{
    internal class TrappingRainWater
    {
        public static int Start(int[] array)
        {
            int left = 0;
            int right = array.Length - 1;
            int leftMax = 0;
            int rightMax = 0;
            int totalWater = 0;

            while (left < right)
            {
                // We compare the left and right heights to determine which side to process
                if (array[left] < array[right])
                {
                    if (array[left] >= leftMax)
                        // If the current height is greater than or equal to the left max, update left max
                        leftMax = array[left];
                    else
                        // If the current height is less than the left max, then we can trap water here
                        totalWater += leftMax - array[left];

                    // Move the left pointer to the right
                    left++;
                }
                else
                {
                    if (array[right] >= rightMax)
                        // If the current height is greater than or equal to the right max, update right max
                        rightMax = array[right];
                    else
                        // If the current height is less than the right max, then we can trap water here
                        totalWater += rightMax - array[right];

                    // Move the right pointer to the left
                    right--;
                }
            }

            return totalWater;
        }
    }
}