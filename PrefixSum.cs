namespace Whiteboard
{
    internal class PrefixSum
    {
        public static int Start(int[] array, int value)
        {
            var prefixCount = new Dictionary<int, int>
            {
                [0] = 1
            };

            int currentSum = 0;
            int count = 0;

            foreach (int num in array)
            {
                currentSum += num;

                if (prefixCount.TryGetValue(currentSum - value, out int frequency))
                {
                    count += frequency;
                }

                if (prefixCount.TryGetValue(currentSum, out int result))
                {
                    prefixCount[currentSum] = ++result;
                }
                else
                {
                    prefixCount[currentSum] = 1;
                }
            }

            return count;
        }
    }
}