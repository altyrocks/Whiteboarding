namespace Whiteboard
{
    internal class FindDuplicates
    {
        public static string Start(int[] input)
        {
            HashSet<int> numbers = new();
            HashSet<int> duplicates = new();

            foreach (int i in input)
            {
                if (!numbers.Add(i))
                {
                    duplicates.Add(i);
                }
            }

            return string.Join(", ", duplicates);
        }
    }
}