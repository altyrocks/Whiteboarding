
using System.Text;

namespace Whiteboard
{
    internal class FizzBuzz
    {
        public static string Start(int input)
        {
            StringBuilder builder = new();

            for (int i = 1; i <= input; i++)
            {
                if (i % 3 == 0 && i % 5 == 0)
                {
                    builder.Append("FizzBuzz");
                }
                else if (i % 3 == 0)
                {
                    builder.Append("Fizz");
                }
                else if (i % 5 == 0)
                {
                    builder.Append("Buzz");
                }
                else
                {
                    builder.Append(i);
                }

                if (i < input)
                {
                    builder.Append(", ");
                }
            }

            return builder.ToString();
        }
    }
}