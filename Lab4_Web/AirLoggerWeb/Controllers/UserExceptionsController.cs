using AirLoggerWeb.Data;
using AirLoggerWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AirLoggerWeb.Controllers;

/// <summary>Удаленный мониторинг таблицы UserException и CRUD-операции над ней.</summary>
public class UserExceptionsController : Controller
{
    private readonly AirLoggerDbContext _db;

    public UserExceptionsController(AirLoggerDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string search, string sort)
    {
        var q = _db.UserExceptions.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(x => x.Message.Contains(search) || x.TargetSite.Contains(search));

        q = sort switch
        {
            "date_asc" => q.OrderBy(x => x.DateTimeExc),
            "form" => q.OrderBy(x => x.IndexForm).ThenByDescending(x => x.DateTimeExc),
            _ => q.OrderByDescending(x => x.DateTimeExc)
        };

        ViewData["Search"] = search;
        ViewData["Sort"] = sort;
        return View(await q.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await _db.UserExceptions.FindAsync(id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        return View(new UserException { DateTimeExc = DateTime.Now, IndexForm = 1 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Message,TargetSite,DateTimeExc,IndexForm")] UserException model)
    {
        if (!ModelState.IsValid) return View(model);
        _db.UserExceptions.Add(model);
        await _db.SaveChangesAsync();
        TempData["Message"] = "Исключение добавлено.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.UserExceptions.FindAsync(id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Message,TargetSite,DateTimeExc,IndexForm")] UserException model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);
        try
        {
            _db.Update(model);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _db.UserExceptions.AnyAsync(x => x.Id == model.Id)) return NotFound();
            throw;
        }
        TempData["Message"] = "Изменения сохранены.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.UserExceptions.FindAsync(id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _db.UserExceptions.FindAsync(id);
        if (item != null)
        {
            try
            {
                _db.UserExceptions.Remove(item);
                await _db.SaveChangesAsync();
                TempData["Message"] = "Исключение удалено.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Нельзя удалить исключение: на него ссылаются записи метаданных журнала.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
