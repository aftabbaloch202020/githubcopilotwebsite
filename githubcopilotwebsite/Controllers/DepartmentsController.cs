using githubcopilotwebsite.Data;
using githubcopilotwebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace githubcopilotwebsite.Controllers;

[Authorize]
public class DepartmentsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search) { var query = db.Departments.AsNoTracking().Include(x => x.Doctors).Include(x => x.Patients).AsQueryable(); if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Name.Contains(search)); ViewBag.Search = search; return View(await query.OrderBy(x => x.Name).ToListAsync()); }
    public IActionResult Create() => View(new Department());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(Department department) { if (!ModelState.IsValid) return View(department); db.Departments.Add(department); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Edit(int id) { var item = await db.Departments.FindAsync(id); return item is null ? NotFound() : View(item); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id, Department department) { if (id != department.Id) return NotFound(); if (!ModelState.IsValid) return View(department); db.Update(department); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
}
