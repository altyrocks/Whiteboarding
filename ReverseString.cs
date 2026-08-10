namespace Whiteboard
{
    internal class ReverseString
    {
        public static string Start(string input)
        {
            var charArray = input.ToCharArray();

            Array.Reverse(charArray);

            return new string(charArray);
        }
    }
}