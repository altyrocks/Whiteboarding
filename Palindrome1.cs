namespace Whiteboard
{
    internal class Palindrome1
    {
        public static bool Start(string input)
        {
            var charArray = input.ToCharArray();

            Array.Reverse(charArray);

            return input == new string(charArray);
        }
    }
}