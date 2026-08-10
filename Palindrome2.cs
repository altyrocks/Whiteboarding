namespace Whiteboard
{
    internal class Palindrome2
    {
        public static bool Start(string input)
        {
            var left = 0;
            var right = input.Length - 1;

            while (left < right)
            {
                if (input[left] != input[right])
                    return false;

                left++;
                right--;
            }

            return true;
        }
    }
}