namespace Whiteboard
{
    internal class LinearSearch
    {
        public static bool Start(int[] input, int value)
        {
            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] == value)
                    return true;
            }

            return false;
        }
    }
}