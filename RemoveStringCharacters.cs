namespace Whiteboard
{
    internal class RemoveStringCharacters
    {
        public static bool Start(string input1, string input2)
        {
            int right1 = input1.Length - 1;
            int right2 = input2.Length - 1;

            while (right1 >= 0 || right2 >= 0)
            {
                right1 = GetNextValidIndex(input1, right1);
                right2 = GetNextValidIndex(input2, right2);

                if (right1 < 0 && right2 < 0) return true;
                if (right1 < 0 || right2 < 0) return false;

                if (input1[right1] != input2[right2]) return false;

                right1--;
                right2--;
            }

            return true;
        }

        private static int GetNextValidIndex(string input, int index)
        {
            int backspaceCount = 0;

            while (index >= 0)
            {
                if (input[index] == '#')
                    backspaceCount++;
                else if (backspaceCount > 0)
                    backspaceCount--;
                else
                    break;

                index--;
            }

            return index;
        }
    }
}