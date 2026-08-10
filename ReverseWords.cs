namespace Whiteboard
{
    internal class ReverseWords
    {
        public static string Start(string input)
        {
            var stringArray = input.Split(" ");

            Array.Reverse(stringArray);

            return string.Join(" ", stringArray);
        }
    }
}