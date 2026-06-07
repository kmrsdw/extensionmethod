using System;

public static class StringExtensions
{
    public static int WordCount(this string str)
    {
        if (string.IsNullOrWhiteSpace(str))
            return 0;

        string[] words = str.Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        return words.Length;
    }

    public static int LengthOfLastWord(this string str)
    {
        if (string.IsNullOrWhiteSpace(str))
            return 0;

        string trimmed = str.TrimEnd();
        int lastSpace = trimmed.LastIndexOf(' ');

        return lastSpace == -1 ? trimmed.Length : trimmed.Length - lastSpace - 1;
    }
}
