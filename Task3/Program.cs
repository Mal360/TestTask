using System.Globalization;
using System.Text.RegularExpressions;

namespace Task3;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Usage: LogStandardizer <input_file> <output_file>");
            return;
        }

        string inputPath = args[0];
        string outputPath = args[1];
        string problemsPath = "problems.txt";

        var validLines = new List<string>();
        var invalidLines = new List<string>();

        foreach (var line in File.ReadLines(inputPath))
        {
            if (TryParseFormat1(line, out var result1))
            {
                validLines.Add(result1);
            }
            else if (TryParseFormat2(line, out var result2))
            {
                validLines.Add(result2);
            }
            else
            {
                invalidLines.Add(line);
            }
        }

        File.WriteAllLines(outputPath, validLines);
        File.WriteAllLines(problemsPath, invalidLines);

        Console.WriteLine($"Processed: {validLines.Count} valid lines.");
        Console.WriteLine($"Invalid lines written to: {problemsPath}");
    }

    static bool TryParseFormat1(string line, out string standardized)
    {
        standardized = null;

        var pattern = @"^(\d{2}\.\d{2}\.\d{4})\s+(\d{2}:\d{2}:\d{2}\.\d{3})\s+([A-Z]+)\s+(.*)$";
        var match = Regex.Match(line, pattern);
        if (!match.Success) return false;

        string dateStr = match.Groups[1].Value;
        string timeStr = match.Groups[2].Value;
        string levelStr = match.Groups[3].Value;
        string message = match.Groups[4].Value.Trim();

        if (!DateTime.TryParseExact(dateStr, "dd.MM.yyyy", null, DateTimeStyles.None, out var date))
            return false;

        string level = NormalizeLevel(levelStr);
        if (level == null) return false;

        string outputDate = date.ToString("dd-MM-yyyy");
        standardized = $"{outputDate}\t{timeStr}\t{level}\tDEFAULT\t{message}";
        return true;
    }

    static bool TryParseFormat2(string line, out string standardized)
    {
        standardized = null;

        var parts = line.Split('|');
        if (parts.Length < 4) return false;

        string dateTimePart = parts[0].Trim();
        string levelPart = parts[1].Trim();
        string method = parts[parts.Length - 2].Trim();
        string message = string.Join("|", parts.Skip(parts.Length - 1)).Trim();

        if (!DateTime.TryParseExact(dateTimePart.Split(' ')[0], "yyyy-MM-dd", null, DateTimeStyles.None, out var date))
            return false;

        string timeStr = dateTimePart.Substring(dateTimePart.IndexOf(' ') + 1);
        string level = NormalizeLevel(levelPart);
        if (level == null) return false;

        string outputDate = date.ToString("dd-MM-yyyy");
        standardized = $"{outputDate}\t{timeStr}\t{level}\t{method}\t{message}";
        return true;
    }

    static string NormalizeLevel(string raw)
    {
        return raw.ToUpperInvariant() switch
        {
            "INFORMATION" => "INFO",
            "INFO" => "INFO",
            "WARNING" => "WARN",
            "WARN" => "WARN",
            "ERROR" => "ERROR",
            "DEBUG" => "DEBUG",
            _ => null
        };
    }
}
