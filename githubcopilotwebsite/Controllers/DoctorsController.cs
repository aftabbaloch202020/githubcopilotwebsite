using githubcopilotwebsite.Data;
using githubcopilotwebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace githubcopilotwebsite.Controllers;

[Authorize(Roles = "Administrator,Receptionist,Doctor")]
public class DoctorsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, string? specialty, bool? active, int page = 1)
    {
        const int pageSize = 6;
        page = Math.Max(1, page);

        var doctors = db.Doctors.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            doctors = doctors.Where(x =>
                (x.FirstName + " " + x.LastName).Contains(search) ||
                x.Specialty.Contains(search) ||
                (x.LicenseNumber != null && x.LicenseNumber.Contains(search)));
        }
        if (!string.IsNullOrWhiteSpace(specialty)) doctors = doctors.Where(x => x.Specialty == specialty);
        if (active.HasValue) doctors = doctors.Where(x => x.IsActive == active.Value);

        var totalDoctors = await doctors.CountAsync();
        var rows = await doctors
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new
            {
                x.Id,
                x.FirstName,
                x.LastName,
                x.Specialty,
                x.Qualifications,
                x.Phone,
                x.Email,
                x.LicenseNumber,
                x.IsActive,
                AppointmentCount = x.Appointments.Count()
            })
            .ToListAsync();

        var model = new DoctorsPageViewModel
        {
            Doctors = rows.Select(x => new DoctorCardViewModel
            {
                Id = x.Id,
                Name = $"Dr. {x.FirstName} {x.LastName}",
                Specialty = x.Specialty,
                Description = string.IsNullOrWhiteSpace(x.Qualifications)
                    ? $"Dedicated {x.Specialty.ToLowerInvariant()} providing thoughtful patient care."
                    : x.Qualifications,
                Phone = x.Phone ?? "Not provided",
                Email = x.Email ?? "Not provided",
                LicenseNumber = x.LicenseNumber ?? "Not provided",
                IsActive = x.IsActive,
                AppointmentCount = x.AppointmentCount,
                PhotoUrl = DoctorPhotoCatalog.ForDoctor(x.Id)
            }).ToList(),
            Specialties = await db.Doctors.AsNoTracking().Where(x => x.Specialty != "").Select(x => x.Specialty).Distinct().OrderBy(x => x).ToListAsync(),
            ActiveDoctors = await db.Doctors.CountAsync(x => x.IsActive),
            SpecialtyCount = await db.Doctors.Select(x => x.Specialty).Distinct().CountAsync(),
            AvailableDoctors = await db.Doctors.CountAsync(x => x.IsActive),
            TotalDoctors = totalDoctors,
            Page = page,
            PageSize = pageSize,
            Search = search,
            Specialty = specialty,
            Active = active
        };
        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var doctor = await db.Doctors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (doctor is null) return NotFound();
        ViewBag.AppointmentCount = await db.Appointments.CountAsync(x => x.DoctorId == id);
        ViewBag.PhotoUrl = DoctorPhotoCatalog.ForDoctor(id);
        return View(doctor);
    }
    public async Task<IActionResult> Create() { ViewBag.Departments = await db.Departments.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync(); return View(new Doctor()); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(Doctor doctor) { if (!ModelState.IsValid) { ViewBag.Departments = await db.Departments.Where(x => x.IsActive).ToListAsync(); return View(doctor); } db.Add(doctor); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Edit(int id) { var d = await db.Doctors.FindAsync(id); if (d is null) return NotFound(); ViewBag.Departments = await db.Departments.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync(); return View(d); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id, Doctor doctor) { if (id != doctor.Id) return NotFound(); if (!ModelState.IsValid) { ViewBag.Departments = await db.Departments.Where(x => x.IsActive).ToListAsync(); return View(doctor); } db.Update(doctor); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Administrator")] public async Task<IActionResult> Delete(int id) { var doctor = await db.Doctors.FindAsync(id); if (doctor is not null) { doctor.IsActive = false; await db.SaveChangesAsync(); } return RedirectToAction(nameof(Index)); }
}
