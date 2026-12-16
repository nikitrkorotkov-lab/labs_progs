using AirLoggerWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace AirLoggerWeb.Data;

/// <summary>Доводит каждую таблицу базы до минимум четырех записей осмысленными данными.</summary>
public static class DbSeeder
{
    private const int MinRows = 4;

    public static void Seed(AirLoggerDbContext db)
    {
        Fill(db, db.Standarts, new[]
        {
            new Standart { Type_Standart = "ГОСТ 7.32-2017", OwnerStandart = "Росстандарт", DataPublicStandart = new DateTime(2017, 10, 24), URL_Standart = "https://guap.ru/standards/db/docs/gost_7.32-2017.pdf" },
            new Standart { Type_Standart = "ISO/IEC 27001", OwnerStandart = "ISO/IEC", DataPublicStandart = new DateTime(2022, 10, 25), URL_Standart = "https://www.iso.org/standard/27001" },
            new Standart { Type_Standart = "ISO 9001", OwnerStandart = "ISO", DataPublicStandart = new DateTime(2015, 9, 23), URL_Standart = "https://www.iso.org/standard/62085.html" },
            new Standart { Type_Standart = "ГОСТ Р 34.10-2012", OwnerStandart = "Росстандарт", DataPublicStandart = new DateTime(2012, 8, 7), URL_Standart = "" },
        }, x => x.Type_Standart);

        Fill(db, db.Professors, new[]
        {
            new Professor { FirstName = "Пётр", LastName = "Иванов", Id_Department = "Кафедра информационных систем" },
            new Professor { FirstName = "Мария", LastName = "Смирнова", Id_Department = "Кафедра программирования" },
            new Professor { FirstName = "Алексей", LastName = "Кузнецов", Id_Department = "Кафедра информационной безопасности" },
            new Professor { FirstName = "Елена", LastName = "Орлова", Id_Department = "Кафедра вычислительных систем" },
        }, x => x.LastName);

        Fill(db, db.Students, new[]
        {
            new Student { FirstName = "Никита", LastName = "Коротков", Id_Group = "3437к" },
            new Student { FirstName = "Анна", LastName = "Белова", Id_Group = "3437к" },
            new Student { FirstName = "Дмитрий", LastName = "Волков", Id_Group = "3438к" },
            new Student { FirstName = "Ольга", LastName = "Назарова", Id_Group = "3438к" },
        }, x => x.LastName);

        var students = db.Students.OrderBy(x => x.Id_Student).Select(x => x.Id_Student).ToList();
        var professors = db.Professors.OrderBy(x => x.Id_Professor).Select(x => x.Id_Professor).ToList();
        var standarts = db.Standarts.OrderBy(x => x.Id_Standart).Select(x => x.Id_Standart).ToList();

        var projectSamples = new[]
        {
            ("AirLogger", "1.0", @"C:\Projects\AirLogger"),
            ("Мониторинг исключений", "1.1", @"C:\Projects\ExceptionMonitor"),
            ("Анализатор журналов", "0.9", @"C:\Projects\LogAnalyzer"),
            ("Учет лабораторных работ", "2.0", @"C:\Projects\LabTracker"),
        };
        Fill(db, db.Projects, projectSamples.Select((p, i) => new Project
        {
            Id_Student = Pick(students, i), ProjectName = p.Item1, VersionProject = p.Item2, CatalogName = p.Item3
        }), x => x.ProjectName);

        var taskSamples = new[]
        {
            ("Лабораторная работа №1. Журнал исключений", new DateTime(2026, 10, 15), "Обработка исключений и запись в файл"),
            ("Лабораторная работа №2. База данных SQL Server", new DateTime(2026, 11, 12), "Проектирование таблиц и запросы"),
            ("Лабораторная работа №3. Клиент на Entity Framework", new DateTime(2026, 12, 3), "Подход Code First и запись исключений в БД"),
            ("Лабораторная работа №4. Web-клиент ASP.NET Core MVC", new DateTime(2026, 12, 24), "CRUD-операции и русификация интерфейса"),
        };
        Fill(db, db.Tasks, taskSamples.Select((t, i) => new TaskItem
        {
            Id_Professor = Pick(professors, i), TaskName = t.Item1, Deadline = t.Item2, ContextTask = t.Item3
        }), x => x.TaskName);

        var projects = db.Projects.OrderBy(x => x.Id_Project).Select(x => x.Id_Project).ToList();
        var tasks = db.Tasks.OrderBy(x => x.Id_Task).Select(x => x.Id_Task).ToList();

        var reportDates = new[] { new DateTime(2026, 10, 20), new DateTime(2026, 11, 17), new DateTime(2026, 12, 8), new DateTime(2026, 12, 22) };
        Fill(db, db.ReportLabWorks, Enumerable.Range(0, 4).Select(i => new ReportLabWork
        {
            TitleReportLW = $"Отчет по лабораторной работе №{i + 1}",
            DateReportLW = reportDates[i],
            VersionReportLW = i == 2 ? "2" : "1",
            Id_Project = Pick(projects, i),
            Id_Student = Pick(students, i)
        }), x => x.TitleReportLW);

        var reports = db.ReportLabWorks.OrderBy(x => x.Id_ReportLW).Select(x => x.Id_ReportLW).ToList();

        Fill(db, db.ArchiveReportLWs, Enumerable.Range(0, 4).Select(i => new ArchiveReportLW
        {
            CatalogName = $@"D:\Archive\LR{i + 1}",
            DateToSaveReportLW = reportDates[i].AddDays(3),
            Id_ReportLW = Pick(reports, i)
        }), x => x.CatalogName);

        var analysis = new[]
        {
            ("Сводка исключений за неделю", "Сводный", "Количество и типы исключений по формам клиента"),
            ("Частые типы исключений", "Статистика", "Распределение исключений по типам"),
            ("Причины сбоев форм", "Причины ошибок", "Анализ причин возникновения исключений"),
            ("Динамика ошибок по формам", "Динамика", "Изменение числа исключений во времени"),
        };
        Fill(db, db.AnalisReports, analysis.Select((a, i) => new AnalisReport
        {
            TitleAnReport = a.Item1, TypeAnReport = a.Item2, ContextAnReport = a.Item3,
            Id_Student = Pick(students, i), Id_Project = Pick(projects, i), Id_Task = Pick(tasks, i)
        }), x => x.TitleAnReport);

        Fill(db, db.MaterialItems, Enumerable.Range(0, 4).Select(i => new Materials
        {
            CatalogName = $@"D:\Materials\Lecture{i + 1}",
            Id_Task = Pick(tasks, i),
            Id_Professor = Pick(professors, i)
        }), x => x.CatalogName);

        var incidents = new[]
        {
            (1, new DateTime(2026, 12, 1, 10, 15, 0), "Нарушение формата ввода в форме 1"),
            (2, new DateTime(2026, 12, 2, 14, 40, 0), "Недоступность сервера баз данных"),
            (3, new DateTime(2026, 12, 3, 9, 5, 0), "Деление на ноль при расчете"),
            (4, new DateTime(2026, 12, 4, 16, 30, 0), "Ошибка чтения конфигурационного файла"),
        };
        Fill(db, db.Incidents, incidents.Select((n, i) => new Incident
        {
            IndexForm = n.Item1, DataTimeIncident = n.Item2, ContextIncident = n.Item3, Id_Standart = Pick(standarts, i)
        }), x => x.ContextIncident);

        var exceptions = new[]
        {
            ("Входная строка имела неверный формат.", "Int32 Parse(System.String)", 1, new DateTime(2026, 12, 10, 9, 12, 0)),
            ("Индекс находился вне границ массива.", "Void GenerateException()", 3, new DateTime(2026, 12, 10, 11, 47, 0)),
            ("Попытка деления на нуль.", "Void Calculate()", 4, new DateTime(2026, 12, 11, 15, 3, 0)),
            ("Не удалось открыть соединение с сервером баз данных.", "Void Connect()", 7, new DateTime(2026, 12, 12, 8, 30, 0)),
        };
        Fill(db, db.UserExceptions, exceptions.Select(e => new UserException
        {
            Message = e.Item1, TargetSite = e.Item2, IndexForm = e.Item3, DateTimeExc = e.Item4
        }), x => x.Message);

        var exIds = db.UserExceptions.OrderBy(x => x.Id).Select(x => x.Id).ToList();
        var incIds = db.Incidents.OrderBy(x => x.Id_Incident).Select(x => x.Id_Incident).ToList();

        Fill(db, db.MetaDatas, Enumerable.Range(0, 4).Select(i => new MetaData
        {
            Id_Professor = Pick(professors, i), Id_Task = Pick(tasks, i), Id_Student = Pick(students, i),
            Id_Project = Pick(projects, i), Id_Exception = Pick(exIds, i), Id_Incident = Pick(incIds, i),
            IndexReplice1 = 10 + i, IndexReplice2 = 1, HasTextLog = i % 2 == 0
        }), x => x.IndexReplice1 + ":" + x.IndexReplice2);
    }

    private static void Fill<T>(AirLoggerDbContext db, DbSet<T> set, IEnumerable<T> samples, Func<T, string> key) where T : class
    {
        int count = set.Count();
        if (count >= MinRows) return;

        var have = set.AsEnumerable().Select(key).ToHashSet();
        foreach (var sample in samples)
        {
            if (count >= MinRows) break;
            if (have.Contains(key(sample))) continue;
            set.Add(sample);
            count++;
        }
        db.SaveChanges();
    }

    private static int Pick(List<int> ids, int i) => ids[i % ids.Count];
}
