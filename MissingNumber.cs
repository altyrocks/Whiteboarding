
namespace Whiteboard
{
    internal class MissingNumber
    {
        public static int Start(int[] input)
        {
            Array.Sort(input);

            for (int i = 0; i < input.Length - 1; i++)
            {
                if (input[i] != input[i + 1] - 1)
                    return input[i] + 1;
            }

            return -1;
        } 
    }
}