using System.Text;

namespace Task1;

public class Task1
{
    public string Compress(string input)
    {
        if (string.IsNullOrEmpty(input) || input.Length < 2)
            return input;

        char currentChar = input[0];
        int count = 1;

        string result = "";

        foreach (var myChar in input[1..])
        {
            if (myChar == currentChar)
            {
                count++;
            }
            else
            {
                result += currentChar;
                if (count > 1)
                {
                    result += count;
                    count = 1;
                }
                currentChar = myChar;
            }
        }

        result += currentChar;
        if (count > 1)
            result += count;

        return result;
    }

    public string Decompress(string input)
    {
        if (string.IsNullOrEmpty(input) || input.Length < 2)
            return input;

        var result = new StringBuilder();
        int i = 0;

        while (i < input.Length)
        {
            char currentChar = input[i];
            i++;
            int numStart = i;

            while (i < input.Length && char.IsDigit(input[i]))
            {
                i++;
            }

            if (numStart == i)
            {
                result.Append(currentChar);
            }
            else
            {
                string numStr = input.Substring(numStart, i - numStart);
                int count = int.Parse(numStr);
                result.Append(currentChar, count);
            }
        }

        return result.ToString();
    }
}
