namespace Whiteboard
{
    internal class ContainerWithMostWater
    {
        public static int Start(int[] input)
        {
            var left = 0;
            var right = input.Length - 1;
            var maxArea = 0;

            while (left < right)
            {
                var width = right - left;
                var height = Math.Min(input[left], input[right]);
                var area = width * height;

                maxArea = Math.Max(maxArea, area);

                if (input[left] < input[right])
                    left++;
                else
                    right--;
            }

            return maxArea;
        }
    }
}