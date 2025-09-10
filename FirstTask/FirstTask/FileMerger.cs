using System.Text;

public static class FileMerger
{
    public static int MergeFiles(string dir, string outputFile, string filter)
    {
        int removedCount = 0;
        using var sw = new StreamWriter(outputFile, false, Encoding.UTF8);

        foreach (var file in Directory.GetFiles(dir, "file_*.txt"))
        {
            foreach (var line in File.ReadLines(file, Encoding.UTF8))
            {
                if (line.Contains(filter))
                {
                    removedCount++;
                    continue;
                }
                sw.WriteLine(line);
            }
        }

        return removedCount;
    }
}