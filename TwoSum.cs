namespace Whiteboard
{
    internal class TwoSum
    {
        public static string Start(int[] input, int value)
        {
            HashSet<int> numbers = [];

            foreach (int i in input)
            {
                var compliment = value - i;

                if (numbers.Contains(compliment))
                {
                    return $"{i}, {compliment}";
                }

                numbers.Add(i);
            }

            return "Not Found";
        }
    }
}