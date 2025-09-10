using System.Globalization;
using System.Text;

public static class FileGenerator
{
    private static readonly Random _rand = new();
    private static readonly char[] Latin = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz".ToCharArray();
    private static readonly char[] Cyrillic = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя".ToCharArray();

    public static void GenerateFiles(string dir, int fileCount, int linesPerFile)
    {
        for (int i = 0; i < fileCount; i++)
        {
            string filePath = Path.Combine(dir, $"file_{i + 1}.txt");
            using var sw = new StreamWriter(filePath, false, Encoding.UTF8);

            for (int j = 0; j < linesPerFile; j++)
            {
                string line = GenerateLine();
                sw.WriteLine(line);
            }
        }
    }

    private static string GenerateLine()
    {
        DateTime date = DateTime.Now.AddDays(-_rand.Next(0, 365 * 5));
        string latin = RandomString(Latin, 10);
        string cyrillic = RandomString(Cyrillic, 10);
        int evenInt = _rand.Next(1, 50_000_000) * 2; // чётное
        double dbl = 1 + _rand.NextDouble() * 19; // 1..20
        string dblStr = dbl.ToString("F8", CultureInfo.InvariantCulture);

        return $"{date:dd.MM.yyyy}||{latin}||{cyrillic}||{evenInt}||{dblStr}||";
    }

    private static string RandomString(char[] alphabet, int len)
    {
        var sb = new StringBuilder(len);
        for (int i = 0; i < len; i++)
            sb.Append(alphabet[_rand.Next(alphabet.Length)]);
        return sb.ToString();
    }
}