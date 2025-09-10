using System.Globalization;
using System.Text;
using Npgsql; 

class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8; 

        string baseDir = Path.Combine(Directory.GetCurrentDirectory(), "files");
        Directory.CreateDirectory(baseDir);

        // 1. Генерация файлов
        Console.WriteLine("Генерация файлов...");
        FileGenerator.GenerateFiles(baseDir, 100, 100_000);

        // 2. Объединение файлов с фильтрацией
        Console.WriteLine("Объединение файлов...");
        string mergedFile = Path.Combine(baseDir, "merged.txt");
        int removed = FileMerger.MergeFiles(baseDir, mergedFile, "abc");
        Console.WriteLine($"Удалено строк: {removed}");

        // 3. Импорт в PostgreSQL
        Console.WriteLine("Импорт в PostgreSQL...");
        string connectionString = "Host=localhost;Username=postgres;Password=aszx;Database=testdb";
        await FileImporter.ImportToDbAsync(mergedFile, connectionString);

        Console.WriteLine("Готово!");
    }
}