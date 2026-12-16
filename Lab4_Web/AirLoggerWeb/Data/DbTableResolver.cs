using Microsoft.Data.SqlClient;

namespace AirLoggerWeb.Data;

/// <summary>
/// База из ЛР3 создана Entity Framework 6, который сам подбирает имена таблиц (обычно множественное число).
/// Класс читает фактические имена из базы, чтобы отображение в EF Core совпало с ними.
/// Если базы еще нет, используются имена по умолчанию.
/// </summary>
public static class DbTableResolver
{
    public static readonly string[] EntityNames =
    {
        "Student", "Professor", "Project", "ReportLabWork", "ArchiveReportLW", "Task",
        "AnalisReport", "Materials", "MetaData", "UserException", "Incident", "Standart"
    };

    private static readonly Dictionary<string, string> Names = new();

    public static void Load(string connectionString)
    {
        try
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'", conn);
            using var reader = cmd.ExecuteReader();
            var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            while (reader.Read()) existing.Add(reader.GetString(0));

            foreach (var entity in EntityNames)
            {
                foreach (var candidate in new[] { entity, entity + "s" })
                {
                    if (existing.Contains(candidate))
                    {
                        Names[entity] = candidate;
                        break;
                    }
                }
            }
        }
        catch
        {
            // Базы нет или сервер недоступен: используются имена по умолчанию.
        }
    }

    public static string For(string entity)
    {
        if (Names.TryGetValue(entity, out var name)) return name;
        return entity.EndsWith("s") ? entity : entity + "s";
    }
}
