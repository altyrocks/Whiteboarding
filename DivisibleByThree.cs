namespace Whiteboard
{
    internal class DivisibleByThree
    {
        public static int Start(int startingNumber, int endingNumber)
        {
            var count = 0;

            for (var i = startingNumber; i <= endingNumber; i++)
            {
                if (i % 3 == 0)
                {
                    count++;
                }
            }

            return count;
        }
    }
}