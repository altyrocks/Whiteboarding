namespace Whiteboard
{
    internal class UniqueString
    {
        public static bool Start(string input)
        {
            return input.Length == input.Distinct().Count();
        }
    }
}