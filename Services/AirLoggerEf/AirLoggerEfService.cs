using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;

namespace labs_prog.Services.AirLoggerEf
{
    /// <summary>Операции с БД AirLogger через Entity Framework: создание БД (Code First),
    /// просмотр таблиц, тестовые данные и запись исключений в UserException.</summary>
    public class AirLoggerEfService
    {
        public static readonly string[] TableNames =
        {
            "Student", "Professor", "Project", "ReportLabWork", "ArchiveReportLW", "Task",
            "AnalisReport", "Materials", "MetaData", "UserException", "Incident", "Standart"
        };

        private readonly string _connectionString;

        public AirLoggerEfService(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>Code First: если базы нет, EF создает ее и все таблицы по классам-сущностям.</summary>
        public void EnsureDatabase()
        {
            Database.SetInitializer(new CreateDatabaseIfNotExists<AirLoggerContext>());
            using (var c = new AirLoggerContext(_connectionString))
                c.Database.Initialize(true);
        }

        public DataTable Read(string tableName)
        {
            using (var c = new AirLoggerContext(_connectionString))
            {
                switch (tableName)
                {
                    case "Student": return ToTable(c.Students.AsNoTracking().ToList());
                    case "Professor": return ToTable(c.Professors.AsNoTracking().ToList());
                    case "Project": return ToTable(c.Projects.AsNoTracking().ToList());
                    case "ReportLabWork": return ToTable(c.ReportLabWorks.AsNoTracking().ToList());
                    case "ArchiveReportLW": return ToTable(c.ArchiveReportLWs.AsNoTracking().ToList());
                    case "Task": return ToTable(c.Tasks.AsNoTracking().ToList());
                    case "AnalisReport": return ToTable(c.AnalisReports.AsNoTracking().ToList());
                    case "Materials": return ToTable(c.MaterialItems.AsNoTracking().ToList());
                    case "MetaData": return ToTable(c.MetaDatas.AsNoTracking().ToList());
                    case "UserException":
                        return ToTable(c.UserExceptions.AsNoTracking().OrderByDescending(x => x.Id).ToList());
                    case "Incident": return ToTable(c.Incidents.AsNoTracking().ToList());
                    case "Standart": return ToTable(c.Standarts.AsNoTracking().ToList());
                    default: throw new ArgumentException("Неизвестная таблица: " + tableName);
                }
            }
        }

        /// <summary>Запись исключения в таблицу UserException (режим реального времени).</summary>
        public void LogException(Exception ex, int indexForm)
        {
            if (ex == null) return;
            using (var c = new AirLoggerContext(_connectionString))
            {
                c.UserExceptions.Add(new UserException
                {
                    Message = ex.Message,
                    TargetSite = ex.TargetSite != null ? ex.TargetSite.ToString() : ex.Source,
                    DateTimeExc = DateTime.Now,
                    IndexForm = indexForm
                });
                c.SaveChanges();
            }
        }

        /// <summary>Добавляет тестовые данные во все таблицы. Если данные уже есть — ничего не делает.</summary>
        public bool Seed()
        {
            using (var c = new AirLoggerContext(_connectionString))
            {
                if (c.Students.Any()) return false;

                var prof = new Professor { FirstName = "Пётр", LastName = "Иванов", Id_Department = "Информатика" };
                var stu = new Student { FirstName = "Никита", LastName = "Коротков", Id_Group = "3437к" };
                var std = new Standart
                {
                    Type_Standart = "ГОСТ 7.32-2017",
                    OwnerStandart = "Росстандарт",
                    DataPublicStandart = new DateTime(2017, 10, 24),
                    URL_Standart = "https://guap.ru/standards/db/docs/gost_7.32-2017.pdf"
                };
                var proj = new Project { Student = stu, ProjectName = "AirLogger", VersionProject = "1.0", CatalogName = @"C:\Projects\AirLogger" };
                var task = new Task { Professor = prof, TaskName = "Лабораторная работа №3", Deadline = new DateTime(2026, 12, 20), ContextTask = "Desktop-клиент логирования исключений" };
                var rep = new ReportLabWork { Project = proj, Student = stu, TitleReportLW = "Отчет по ЛР3", DateReportLW = new DateTime(2026, 12, 3), VersionReportLW = "1" };
                var arch = new ArchiveReportLW { ReportLabWork = rep, CatalogName = @"D:\Archive\LR3", DateToSaveReportLW = new DateTime(2026, 12, 3) };
                var an = new AnalisReport { Student = stu, Project = proj, Task = task, TitleAnReport = "Анализ исключений", TypeAnReport = "Исключения", ContextAnReport = "Сводка по зафиксированным исключениям" };
                var mat = new Materials { Task = task, Professor = prof, CatalogName = @"D:\Materials\LR3" };
                var inc = new Incident { IndexForm = 1, DataTimeIncident = DateTime.Now, ContextIncident = "Тестовый инцидент", Standart = std };
                var exc = new UserException { Message = "Тестовое исключение (Seed)", TargetSite = "AirLoggerEfService.Seed", DateTimeExc = DateTime.Now, IndexForm = 3 };
                var meta1 = new MetaData { Professor = prof, Task = task, Student = stu, Project = proj, UserException = exc, Incident = inc, IndexReplice1 = 1, IndexReplice2 = 1, HasTextLog = true };
                var meta2 = new MetaData { ParentMetaData = meta1, Project = proj, IndexReplice1 = 2, IndexReplice2 = 1, HasTextLog = false };

                c.MetaDatas.AddRange(new[] { meta1, meta2 });
                c.ArchiveReportLWs.Add(arch);
                c.AnalisReports.Add(an);
                c.MaterialItems.Add(mat);
                c.SaveChanges();
                return true;
            }
        }

        private static DataTable ToTable<T>(IEnumerable<T> rows)
        {
            var props = typeof(T).GetProperties().Where(p => IsScalar(p.PropertyType)).ToArray();
            var table = new DataTable();
            foreach (var p in props)
                table.Columns.Add(p.Name, Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType);
            foreach (var r in rows)
            {
                var row = table.NewRow();
                foreach (var p in props)
                    row[p.Name] = p.GetValue(r) ?? DBNull.Value;
                table.Rows.Add(row);
            }
            return table;
        }

        private static bool IsScalar(Type t)
        {
            t = Nullable.GetUnderlyingType(t) ?? t;
            return t.IsPrimitive || t == typeof(string) || t == typeof(DateTime) || t == typeof(decimal);
        }
    }
}
