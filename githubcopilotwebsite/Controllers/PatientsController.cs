using githubcopilotwebsite.Data;
using githubcopilotwebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace githubcopilotwebsite.Controllers;

[Authorize(Roles = "Administrator,Receptionist,Doctor")]
public class PatientsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, int? departmentId) { var q = db.Patients.Include(x => x.Department).AsQueryable(); if (!string.IsNullOrWhiteSpace(search)) q = q.Where(x => x.MedicalRecordNumber.Contains(search) || x.FirstName.Contains(search) || x.LastName.Contains(search) || (x.Phone ?? "").Contains(search)); if (departmentId.HasValue) q = q.Where(x => x.DepartmentId == departmentId); ViewBag.Search = search; ViewBag.DepartmentId = departmentId; ViewBag.Departments = await db.Departments.OrderBy(x => x.Name).ToListAsync(); return View(await q.OrderBy(x => x.LastName).ToListAsync()); }
    public async Task<IActionResult> Create() { ViewBag.Departments = await db.Departments.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync(); return View(new Patient { MedicalRecordNumber = $"MRN-{DateTime.UtcNow:yyyyMMddHHmmss}" }); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(Patient patient) { if (!ModelState.IsValid) { ViewBag.Departments = await db.Departments.Where(x => x.IsActive).ToListAsync(); return View(patient); } patient.RegisteredAt = DateTime.UtcNow; db.Add(patient); await db.SaveChangesAsync(); TempData["Success"] = "Patient registered successfully."; return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Edit(int id) { var patient = await db.Patients.FindAsync(id); if (patient is null) return NotFound(); ViewBag.Departments = await db.Departments.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync(); return View(patient); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id, Patient patient) { if (id != patient.Id) return NotFound(); if (!ModelState.IsValid) { ViewBag.Departments = await db.Departments.Where(x => x.IsActive).ToListAsync(); return View(patient); } db.Update(patient); await db.SaveChangesAsync(); TempData["Success"] = "Patient updated."; return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Details(int id) { var p = await db.Patients.Include(x => x.Appointments).ThenInclude(x => x.Doctor).Include(x => x.Admissions).Include(x => x.Invoices).SingleOrDefaultAsync(x => x.Id == id); return p is null ? NotFound() : View(p); }
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Administrator")] public async Task<IActionResult> Delete(int id) { var p = await db.Patients.FindAsync(id); if (p is not null) { db.Remove(p); await db.SaveChangesAsync(); } return RedirectToAction(nameof(Index)); }
}
