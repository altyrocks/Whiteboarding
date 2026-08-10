namespace Whiteboard
{
    internal class Permutations
    {
        public static bool Start(string input1, string input2)
        {
            var charArray1 = input1.ToCharArray();
            var charArray2 = input2.ToCharArray();

            Array.Sort(charArray1);
            Array.Sort(charArray2);

            return charArray1.SequenceEqual(charArray2);
        }
    }
}