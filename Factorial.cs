namespace Whiteboard
{
    internal class Factorial
    {
        public static int Start(int input)
        {
            if (input == 0)
                return 1;

            return input * Start(input - 1);
        }
    }
}