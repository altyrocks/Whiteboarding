namespace Whiteboard
{
    internal class FindMaximumNumber
    {
        public static int Start(int[] input)
        {
            var max = int.MinValue;

            foreach (var i in input)
            {
                if (i > max)
                {
                    max = i;
                }
            }

            return max;
        }
    }
}