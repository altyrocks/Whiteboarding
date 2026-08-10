namespace Whiteboard
{
    internal class TwoPointerSameDirectionOneLine
    {
        public static string Start(List<int> input)
        {
            return $"[{string.Join(", ", input.Distinct())}]";
        }
    }
}