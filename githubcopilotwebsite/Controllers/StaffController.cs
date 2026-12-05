using githubcopilotwebsite.Data;
using githubcopilotwebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace githubcopilotwebsite.Controllers;

[Authorize]
public class StaffController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search) { var query = db.Staff.AsNoTracking().Include(x => x.Department).AsQueryable(); if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.StaffNumber.Contains(search) || x.FirstName.Contains(search) || x.LastName.Contains(search) || x.Designation.Contains(search)); ViewBag.Search = search; return View(await query.OrderBy(x => x.LastName).ToListAsync()); }
    public async Task<IActionResult> Details(int id) { var item = await db.Staff.AsNoTracking().Include(x => x.Department).FirstOrDefaultAsync(x => x.Id == id); return item is null ? NotFound() : View(item); }
    public async Task<IActionResult> Create() { ViewBag.Departments = await db.Departments.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync(); return View(new Staff()); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(Staff staff) { if (!ModelState.IsValid) { ViewBag.Departments = await db.Departments.Where(x => x.IsActive).ToListAsync(); return View(staff); } db.Staff.Add(staff); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Edit(int id) { var item = await db.Staff.FindAsync(id); if (item is null) return NotFound(); ViewBag.Departments = await db.Departments.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync(); return View(item); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id, Staff staff) { if (id != staff.Id) return NotFound(); if (!ModelState.IsValid) { ViewBag.Departments = await db.Departments.Where(x => x.IsActive).ToListAsync(); return View(staff); } db.Update(staff); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
}
