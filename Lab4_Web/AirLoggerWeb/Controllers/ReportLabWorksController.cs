using AirLoggerWeb.Data;
using AirLoggerWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AirLoggerWeb.Controllers;

/// <summary>Вариант 12: CRUD-операции над сущностью ReportLabWork.</summary>
public class ReportLabWorksController : Controller
{
    private readonly AirLoggerDbContext _db;

    public ReportLabWorksController(AirLoggerDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string search)
    {
        var q = _db.ReportLabWorks.Include(r => r.Project).Include(r => r.Student).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(r => r.TitleReportLW.Contains(search));

        ViewData["Search"] = search;
        return View(await q.OrderByDescending(r => r.DateReportLW).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await Load(id);
        if (item == null) return NotFound();
        return View(item);
    }

    public async Task<IActionResult> Create()
    {
        await FillLists();
        return View(new ReportLabWork { DateReportLW = DateTime.Today, VersionReportLW = "1" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TitleReportLW,DateReportLW,VersionReportLW,Id_Project,Id_Student")] ReportLabWork model)
    {
        if (ModelState.IsValid)
        {
            _db.ReportLabWorks.Add(model);
            await _db.SaveChangesAsync();
            TempData["Message"] = "Отчет добавлен.";
            return RedirectToAction(nameof(Index));
        }
        await FillLists(model.Id_Project, model.Id_Student);
        return View(model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.ReportLabWorks.FindAsync(id);
        if (item == null) return NotFound();
        await FillLists(item.Id_Project, item.Id_Student);
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id_ReportLW,TitleReportLW,DateReportLW,VersionReportLW,Id_Project,Id_Student")] ReportLabWork model)
    {
        if (id != model.Id_ReportLW) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                _db.Update(model);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _db.ReportLabWorks.AnyAsync(r => r.Id_ReportLW == model.Id_ReportLW)) return NotFound();
                throw;
            }
            TempData["Message"] = "Изменения сохранены.";
            return RedirectToAction(nameof(Index));
        }
        await FillLists(model.Id_Project, model.Id_Student);
        return View(model);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await Load(id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _db.ReportLabWorks.FindAsync(id);
        if (item != null)
        {
            try
            {
                _db.ReportLabWorks.Remove(item);
                await _db.SaveChangesAsync();
                TempData["Message"] = "Отчет удален.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Нельзя удалить отчет: на него ссылаются записи архива отчетов.";
            }
        }
        return RedirectToAction(nameof(Index));
    }

    private Task<ReportLabWork> Load(int id) =>
        _db.ReportLabWorks.Include(r => r.Project).Include(r => r.Student)
            .FirstOrDefaultAsync(r => r.Id_ReportLW == id);

    private async Task FillLists(int? projectId = null, int? studentId = null)
    {
        var projects = await _db.Projects.OrderBy(p => p.ProjectName).ToListAsync();
        ViewBag.Projects = new SelectList(projects, "Id_Project", "ProjectName", projectId);

        var students = await _db.Students.OrderBy(s => s.LastName)
            .Select(s => new { s.Id_Student, Name = s.LastName + " " + s.FirstName })
            .ToListAsync();
        ViewBag.Students = new SelectList(students, "Id_Student", "Name", studentId);
    }
}
