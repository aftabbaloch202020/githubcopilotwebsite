using githubcopilotwebsite.Data;
using githubcopilotwebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace githubcopilotwebsite.Controllers;

[Authorize]
public class OperationsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Appointments(string? search, AppointmentStatus? status) { var query = db.Appointments.Include(x => x.Patient).Include(x => x.Doctor).AsQueryable(); if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Patient.FirstName.Contains(search) || x.Patient.LastName.Contains(search) || x.Doctor.LastName.Contains(search)); if (status.HasValue) query = query.Where(x => x.Status == status); ViewBag.Search = search; ViewBag.Status = status; return View(await query.OrderBy(x => x.ScheduledAt).ToListAsync()); }
    public async Task<IActionResult> CreateAppointment() { ViewBag.Patients = await db.Patients.OrderBy(x => x.LastName).ToListAsync(); ViewBag.Doctors = await db.Doctors.Where(x => x.IsActive).OrderBy(x => x.LastName).ToListAsync(); return View(new Appointment { ScheduledAt = DateTime.Today.AddHours(9) }); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> CreateAppointment(Appointment item) { if (await db.Appointments.AnyAsync(x => x.DoctorId == item.DoctorId && x.ScheduledAt == item.ScheduledAt && x.Status == AppointmentStatus.Scheduled)) ModelState.AddModelError(nameof(item.ScheduledAt), "This doctor already has a scheduled appointment at that time."); if (!ModelState.IsValid) { ViewBag.Patients = await db.Patients.ToListAsync(); ViewBag.Doctors = await db.Doctors.Where(x => x.IsActive).ToListAsync(); return View(item); } db.Add(item); await db.SaveChangesAsync(); return RedirectToAction(nameof(Appointments)); }
    public async Task<IActionResult> EditAppointment(int id) { var item = await db.Appointments.FindAsync(id); if (item is null) return NotFound(); await LoadAppointmentOptions(); return View(item); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> EditAppointment(int id, Appointment item) { if (id != item.Id) return NotFound(); if (await db.Appointments.AnyAsync(x => x.Id != id && x.DoctorId == item.DoctorId && x.ScheduledAt == item.ScheduledAt && x.Status == AppointmentStatus.Scheduled)) ModelState.AddModelError(nameof(item.ScheduledAt), "This doctor already has a scheduled appointment at that time."); if (!ModelState.IsValid) { await LoadAppointmentOptions(); return View(item); } db.Update(item); await db.SaveChangesAsync(); return RedirectToAction(nameof(Appointments)); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> CancelAppointment(int id) { var item = await db.Appointments.FindAsync(id); if (item is not null) { item.Status = AppointmentStatus.Cancelled; await db.SaveChangesAsync(); } return RedirectToAction(nameof(Appointments)); }
    public async Task<IActionResult> Admissions() => View(await db.Admissions.Include(x => x.Patient).OrderByDescending(x => x.AdmittedAt).ToListAsync());
    public async Task<IActionResult> Admit() { ViewBag.Patients = await db.Patients.OrderBy(x => x.LastName).ToListAsync(); return View(new Admission()); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Admit(Admission item) { if (!ModelState.IsValid) { ViewBag.Patients = await db.Patients.ToListAsync(); return View(item); } db.Add(item); await db.SaveChangesAsync(); return RedirectToAction(nameof(Admissions)); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Discharge(int id) { var a = await db.Admissions.FindAsync(id); if (a is not null) { a.Status = AdmissionStatus.Discharged; a.DischargedAt = DateTime.UtcNow; await db.SaveChangesAsync(); } return RedirectToAction(nameof(Admissions)); }
    public async Task<IActionResult> Billing(string? search, PaymentStatus? status, int pageNumber = 1)
    {
        const int pageSize = 8;
        pageNumber = Math.Max(1, pageNumber);
        var allInvoices = db.Invoices.AsNoTracking();
        var query = allInvoices.Include(x => x.Patient).Include(x => x.Payments).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.InvoiceNumber.Contains(search) || x.Patient.FirstName.Contains(search) || x.Patient.LastName.Contains(search));
        if (status.HasValue) query = query.Where(x => x.Status == status);
        var totalInvoices = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalInvoices / (double)pageSize));
        pageNumber = Math.Min(pageNumber, totalPages);
        var invoices = await query.OrderByDescending(x => x.IssuedAt).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        return View(new BillingViewModel
        {
            Invoices = invoices,
            Search = search,
            Status = status,
            Page = pageNumber,
            PageSize = pageSize,
            TotalPages = totalPages,
            TotalInvoices = await allInvoices.CountAsync(),
            TotalInvoiced = await allInvoices.SumAsync(x => x.Amount),
            TotalPayments = await allInvoices.SumAsync(x => x.PaidAmount),
            PendingPayments = await allInvoices.Where(x => x.Status != PaymentStatus.Paid).SumAsync(x => x.Amount - x.PaidAmount),
            TotalOutstanding = await allInvoices.SumAsync(x => x.Amount - x.PaidAmount)
        });
    }
    public async Task<IActionResult> RecordPayment(int id) { var invoice = await db.Invoices.FindAsync(id); return invoice is null ? NotFound() : View(new PaymentViewModel { InvoiceId = invoice.Id, InvoiceNumber = invoice.InvoiceNumber, Amount = invoice.Amount - invoice.PaidAmount }); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> RecordPayment(PaymentViewModel model) { var invoice = await db.Invoices.FindAsync(model.InvoiceId); if (invoice is null) return NotFound(); if (model.Amount <= 0 || model.Amount > invoice.Amount - invoice.PaidAmount) ModelState.AddModelError(nameof(model.Amount), "Payment must be greater than zero and no more than the remaining balance."); if (!ModelState.IsValid) return View(model); invoice.PaidAmount += model.Amount; invoice.Status = invoice.PaidAmount >= invoice.Amount ? PaymentStatus.Paid : PaymentStatus.PartiallyPaid; invoice.PaidAt = DateTime.UtcNow; db.Payments.Add(new Payment { InvoiceId = invoice.Id, ReceiptNumber = $"RCT-{DateTime.UtcNow:yyyyMMddHHmmssfff}", Amount = model.Amount, Method = model.Method }); await db.SaveChangesAsync(); return RedirectToAction(nameof(Billing)); }
    public async Task<IActionResult> Medicines(string? search, string? category)
    {
        var query = db.Medicines.AsNoTracking().Where(x => x.IsActive);
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Name.Contains(search) || (x.Category ?? "").Contains(search) || (x.Manufacturer ?? "").Contains(search));
        if (!string.IsNullOrWhiteSpace(category)) query = query.Where(x => x.Category == category);
        var medicines = await query.OrderBy(x => x.Name).ToListAsync();
        var allMedicines = db.Medicines.AsNoTracking().Where(x => x.IsActive);
        return View(new PharmacyInventoryViewModel
        {
            Medicines = medicines,
            Categories = await db.Medicines.AsNoTracking().Where(x => x.IsActive && x.Category != null).Select(x => x.Category!).Distinct().OrderBy(x => x).ToListAsync(),
            Search = search,
            Category = category,
            TotalMedicines = await allMedicines.CountAsync(),
            InStockCount = await allMedicines.CountAsync(x => x.StockQuantity >= 10),
            LowStockCount = await allMedicines.CountAsync(x => x.StockQuantity < 10),
            TotalStockValue = await allMedicines.SumAsync(x => x.StockQuantity * x.UnitPrice)
        });
    }
    public IActionResult AddMedicine() => View(new Medicine { IsActive = true, ExpiryDate = DateTime.Today.AddYears(1) });
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> AddMedicine(Medicine item) { if (!ModelState.IsValid) return View(item); db.Add(item); await db.SaveChangesAsync(); TempData["Success"] = "Medicine added to inventory."; return RedirectToAction(nameof(Medicines)); }
    public async Task<IActionResult> EditMedicine(int id) { var item = await db.Medicines.FindAsync(id); return item is null ? NotFound() : View(item); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> EditMedicine(int id, Medicine item) { if (id != item.Id) return NotFound(); if (!ModelState.IsValid) return View(item); db.Update(item); await db.SaveChangesAsync(); TempData["Success"] = "Medicine details updated."; return RedirectToAction(nameof(Medicines)); }
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Administrator")] public async Task<IActionResult> DeleteMedicine(int id) { var item = await db.Medicines.FindAsync(id); if (item is not null) { db.Remove(item); await db.SaveChangesAsync(); TempData["Success"] = "Medicine removed from inventory."; } return RedirectToAction(nameof(Medicines)); }
    private async Task LoadAppointmentOptions() { ViewBag.Patients = await db.Patients.OrderBy(x => x.LastName).ToListAsync(); ViewBag.Doctors = await db.Doctors.Where(x => x.IsActive).OrderBy(x => x.LastName).ToListAsync(); }
}
