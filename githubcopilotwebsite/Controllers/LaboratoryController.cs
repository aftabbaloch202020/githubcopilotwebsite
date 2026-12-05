using githubcopilotwebsite.Data;
using githubcopilotwebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace githubcopilotwebsite.Controllers;

[Authorize]
public class LaboratoryController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, LaboratoryStatus? status) { var query = db.LaboratoryTests.AsNoTracking().Include(x => x.Patient).Include(x => x.Doctor).AsQueryable(); if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.TestNumber.Contains(search) || x.TestName.Contains(search) || x.Patient.FirstName.Contains(search) || x.Patient.LastName.Contains(search)); if (status.HasValue) query = query.Where(x => x.Status == status); ViewBag.Search = search; ViewBag.Status = status; return View(await query.OrderByDescending(x => x.TestDate).ToListAsync()); }
    public async Task<IActionResult> Create() { await LoadOptions(); return View(new LaboratoryTest()); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(LaboratoryTest test) { if (!ModelState.IsValid) { await LoadOptions(); return View(test); } test.TestNumber = string.IsNullOrWhiteSpace(test.TestNumber) ? $"LAB-{DateTime.UtcNow:yyyyMMddHHmmssfff}" : test.TestNumber; db.LaboratoryTests.Add(test); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Edit(int id) { var test = await db.LaboratoryTests.FindAsync(id); if (test is null) return NotFound(); await LoadOptions(); return View(test); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id, LaboratoryTest test) { if (id != test.Id) return NotFound(); if (!ModelState.IsValid) { await LoadOptions(); return View(test); } db.Update(test); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
    private async Task LoadOptions() { ViewBag.Patients = await db.Patients.OrderBy(x => x.LastName).ToListAsync(); ViewBag.Doctors = await db.Doctors.Where(x => x.IsActive).OrderBy(x => x.LastName).ToListAsync(); }
}
