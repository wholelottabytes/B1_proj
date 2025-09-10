using System.Globalization;
using Npgsql;
using System.Text;

public static class FileImporter
{
    public static async Task ImportToDbAsync(string filePath, string connectionString)
    {
        using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();

        // создаём таблицу (повторяемая операция)
        string createTable = @"
            CREATE TABLE IF NOT EXISTS records (
                id SERIAL PRIMARY KEY,
                date DATE,
                latin VARCHAR(20),
                cyrillic VARCHAR(20),
                even_int BIGINT,
                dbl NUMERIC(20,8)
            );";
        using (var cmd = new NpgsqlCommand(createTable, conn))
            await cmd.ExecuteNonQueryAsync();

        var lines = File.ReadLines(filePath, Encoding.UTF8).ToList();
        int total = lines.Count;
        int processed = 0;

        foreach (var line in lines)
        {
            var parts = line.Split("||", StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 5) continue;

            string sql = "INSERT INTO records(date, latin, cyrillic, even_int, dbl) VALUES (@d, @l, @c, @i, @db)";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("d", DateTime.ParseExact(parts[0], "dd.MM.yyyy", null));
            cmd.Parameters.AddWithValue("l", parts[1]);
            cmd.Parameters.AddWithValue("c", parts[2]);
            cmd.Parameters.AddWithValue("i", long.Parse(parts[3]));
            cmd.Parameters.AddWithValue("db", decimal.Parse(parts[4], CultureInfo.InvariantCulture));

            await cmd.ExecuteNonQueryAsync();

            processed++;
            if (processed % 10000 == 0)
                Console.WriteLine($"Импортировано {processed}/{total}");
        }

        Console.WriteLine($"Импорт завершён. Всего строк: {processed}");
    }
}