using githubcopilotwebsite.Data;
using githubcopilotwebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace githubcopilotwebsite.Controllers;

[Authorize]
public class DashboardController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(int range = 7)
    {
        range = range is 30 or 90 ? range : 7;
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var trendStart = today.AddDays(-(range - 1));
        var comparisonStart = today.AddDays(-30);
        var previousComparisonStart = comparisonStart.AddDays(-30);
        var appointments = db.Appointments.AsNoTracking();
        var invoices = db.Invoices.AsNoTracking();
        var topDoctorRows = await db.Doctors.AsNoTracking()
            .Select(x => new
            {
                x.Id,
                Name = $"Dr. {x.FirstName} {x.LastName}",
                x.Specialty,
                AppointmentCount = x.Appointments.Count(),
                x.IsActive
            })
            .OrderByDescending(x => x.AppointmentCount)
            .Take(5)
            .ToListAsync();
        var revenueRows = await invoices
            .Where(x => x.IssuedAt >= today.AddDays(-6))
            .GroupBy(x => x.IssuedAt.Date)
            .OrderBy(x => x.Key)
            .Select(x => new { Date = x.Key, Total = x.Sum(y => y.PaidAmount) })
            .ToListAsync();
        var trendRows = await appointments
            .Where(x => x.ScheduledAt >= trendStart && x.ScheduledAt < tomorrow)
            .Select(x => x.ScheduledAt.Date)
            .ToListAsync();
        var departmentRows = await db.Departments.AsNoTracking()
            .Select(x => new { x.Name, PatientCount = x.Patients.Count() })
            .Where(x => x.PatientCount > 0)
            .OrderByDescending(x => x.PatientCount)
            .ToListAsync();
        var recentAppointmentRows = await appointments
            .Include(x => x.Patient)
            .OrderByDescending(x => x.ScheduledAt)
            .Take(3)
            .Select(x => new { x.ScheduledAt, PatientName = x.Patient.FirstName + " " + x.Patient.LastName })
            .ToListAsync();
        var recentInvoiceRows = await invoices
            .OrderByDescending(x => x.IssuedAt)
            .Take(3)
            .Select(x => new { x.IssuedAt, x.InvoiceNumber })
            .ToListAsync();
        var recentPatientRows = await db.Patients.AsNoTracking()
            .OrderByDescending(x => x.RegisteredAt)
            .Take(3)
            .Select(x => new { x.RegisteredAt, PatientName = x.FirstName + " " + x.LastName })
            .ToListAsync();
        var currentPatients = await db.Patients.CountAsync(x => x.RegisteredAt >= comparisonStart);
        var previousPatients = await db.Patients.CountAsync(x => x.RegisteredAt >= previousComparisonStart && x.RegisteredAt < comparisonStart);
        var currentDoctors = await db.Doctors.CountAsync(x => x.IsActive);
        var previousDoctors = currentDoctors;
        var currentAppointments = await appointments.CountAsync(x => x.ScheduledAt >= comparisonStart);
        var previousAppointments = await appointments.CountAsync(x => x.ScheduledAt >= previousComparisonStart && x.ScheduledAt < comparisonStart);
        var currentEarnings = await invoices.Where(x => x.IssuedAt >= comparisonStart).SumAsync(x => x.PaidAmount);
        var previousEarnings = await invoices.Where(x => x.IssuedAt >= previousComparisonStart && x.IssuedAt < comparisonStart).SumAsync(x => x.PaidAmount);
        var totalDepartmentPatients = departmentRows.Sum(x => x.PatientCount);
        var activityRows = recentAppointmentRows.Select(x => new DashboardActivity("appointment", "New appointment booked", x.PatientName, x.ScheduledAt))
            .Concat(recentInvoiceRows.Select(x => new DashboardActivity("invoice", "Invoice generated", x.InvoiceNumber, x.IssuedAt)))
            .Concat(recentPatientRows.Select(x => new DashboardActivity("patient", "New patient registered", x.PatientName, x.RegisteredAt)))
            .OrderByDescending(x => x.OccurredAt)
            .Take(4)
            .ToList();
        var bucketSize = Math.Max(1, (int)Math.Ceiling(range / 7d));
        var trend = Enumerable.Range(0, 7).Select(bucket =>
        {
            var bucketStart = trendStart.AddDays(bucket * bucketSize);
            var bucketEnd = bucket == 6 ? tomorrow : bucketStart.AddDays(bucketSize);
            return new DashboardTrendPoint(bucketStart.ToString(range == 7 ? "ddd" : "MMM d"), trendRows.Count(x => x >= bucketStart && x < bucketEnd));
        }).ToList();
        var model = new DashboardViewModel
        {
            TotalPatients = await db.Patients.CountAsync(),
            TotalDoctors = await db.Doctors.CountAsync(x => x.IsActive),
            TotalAppointments = await appointments.CountAsync(),
            AppointmentsToday = await appointments.CountAsync(x => x.ScheduledAt >= today && x.ScheduledAt < tomorrow),
            TotalStaff = await db.Staff.CountAsync(x => x.Status == EmploymentStatus.Active),
            TotalDepartments = await db.Departments.CountAsync(x => x.IsActive),
            TotalAdmissions = await db.Admissions.CountAsync(x => x.Status == AdmissionStatus.Admitted),
            CompletedAppointments = await appointments.CountAsync(x => x.Status == AppointmentStatus.Completed),
            PendingAppointments = await appointments.CountAsync(x => x.Status == AppointmentStatus.Scheduled),
            TotalEarnings = await invoices.SumAsync(x => x.PaidAmount),
            OutstandingBalance = await invoices.Where(x => x.Status != PaymentStatus.Paid).SumAsync(x => x.Amount - x.PaidAmount),
            UpcomingAppointments = await appointments.Include(x => x.Patient).Include(x => x.Doctor).Where(x => x.ScheduledAt >= today && x.Status == AppointmentStatus.Scheduled).OrderBy(x => x.ScheduledAt).Take(8).ToListAsync(),
            NewPatients = await db.Patients.AsNoTracking().OrderByDescending(x => x.RegisteredAt).Take(5).ToListAsync(),
            TopDoctors = topDoctorRows
                .Select(x => new DoctorSummary(x.Id, x.Name, x.Specialty, x.AppointmentCount, x.IsActive))
                .ToList(),
            AppointmentStatistics = new[]
            {
                new ChartPoint("Scheduled", await appointments.CountAsync(x => x.Status == AppointmentStatus.Scheduled)),
                new ChartPoint("Completed", await appointments.CountAsync(x => x.Status == AppointmentStatus.Completed)),
                new ChartPoint("Cancelled", await appointments.CountAsync(x => x.Status == AppointmentStatus.Cancelled))
            },
            RevenueStatistics = revenueRows
                .Select(x => new ChartPoint(x.Date.ToString("ddd"), x.Total)).ToList(),
            AppointmentTrend = trend,
            DepartmentDistribution = departmentRows.Select(x => new DepartmentDistributionPoint(x.Name, x.PatientCount, totalDepartmentPatients == 0 ? 0 : (int)Math.Round(x.PatientCount * 100d / totalDepartmentPatients))).ToList(),
            DashboardDoctors = topDoctorRows.Take(3).Select(x => new DashboardDoctor(x.Id, x.Name, x.Specialty, x.AppointmentCount, x.IsActive, DoctorPhotoCatalog.ForDoctor(x.Id))).ToList(),
            RecentActivities = activityRows,
            AppointmentRange = range,
            PatientChangePercent = ChangePercent(currentPatients, previousPatients),
            DoctorChangePercent = ChangePercent(currentDoctors, previousDoctors),
            AppointmentChangePercent = ChangePercent(currentAppointments, previousAppointments),
            EarningsChangePercent = ChangePercent(currentEarnings, previousEarnings)
        };
        return View(model);
    }

    private static decimal ChangePercent(decimal current, decimal previous)
    {
        return previous == 0 ? (current == 0 ? 0 : 100) : Math.Round((current - previous) / previous * 100, 0);
    }
}
