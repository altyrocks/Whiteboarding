// Time Complexity: O(n)
// Space Complexity: O(1)

namespace Whiteboard
{
    internal class MoveZerosToEnd
    {
        public static string Start(List<int> input)
        {
            var counter = 0;

            for (var i = 0; i < input.Count; i++)
            {
                if (input[i] != 0)
                {
                    input[counter] = input[i];
            
                    counter++;
                }
            }

            while (counter < input.Count)
            {
                input[counter] = 0;

                counter++;
            }

            return string.Join(", ", input);
        }
    }
}