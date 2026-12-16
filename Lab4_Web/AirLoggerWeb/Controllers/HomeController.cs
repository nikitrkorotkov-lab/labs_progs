using AirLoggerWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AirLoggerWeb.Controllers;

public class HomeController : Controller
{
    private readonly AirLoggerDbContext _db;

    public HomeController(AirLoggerDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var stats = new List<KeyValuePair<string, int>>();
        try
        {
            stats.Add(new("Студенты", await _db.Students.CountAsync()));
            stats.Add(new("Преподаватели", await _db.Professors.CountAsync()));
            stats.Add(new("Проекты", await _db.Projects.CountAsync()));
            stats.Add(new("Задачи", await _db.Tasks.CountAsync()));
            stats.Add(new("Отчеты по лабораторным работам", await _db.ReportLabWorks.CountAsync()));
            stats.Add(new("Записи архива отчетов", await _db.ArchiveReportLWs.CountAsync()));
            stats.Add(new("Аналитические отчеты", await _db.AnalisReports.CountAsync()));
            stats.Add(new("Учебные материалы", await _db.MaterialItems.CountAsync()));
            stats.Add(new("Исключения", await _db.UserExceptions.CountAsync()));
            stats.Add(new("Инциденты", await _db.Incidents.CountAsync()));
            stats.Add(new("Стандарты", await _db.Standarts.CountAsync()));
            stats.Add(new("Метаданные журнала", await _db.MetaDatas.CountAsync()));
        }
        catch (Exception ex)
        {
            ViewData["DbError"] = "Не удалось получить данные из базы: " + (ex.InnerException?.Message ?? ex.Message);
        }
        return View(stats);
    }

    public IActionResult Error() => View();
}
