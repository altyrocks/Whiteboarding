namespace Whiteboard
{
    internal class LongestPalindromicSubstring
    {
        public static string Start(string input)
        {
            if (string.IsNullOrEmpty(input) || input.Length < 1)
                return "";

            int start = 0;
            int end = 0;

            for (int i = 0; i < input.Length; i++)
            {
                int length1 = ExpandFromCenter(input, i, i);     // odd length
                int length2 = ExpandFromCenter(input, i, i + 1); // even length

                int length = Math.Max(length1, length2);

                if (length > end - start)
                {
                    start = i - (length - 1) / 2;
                    end = i + length / 2;
                }
            }

            return input.Substring(start, end - start + 1);
        }

        private static int ExpandFromCenter(string input, int left, int right)
        {
            while (left >= 0 && right < input.Length && input[left] == input[right])
            {
                left--;
                right++;
            }

            return right - left - 1;
        }
    }
}