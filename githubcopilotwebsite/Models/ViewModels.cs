namespace githubcopilotwebsite.Models;

public sealed class DashboardViewModel
{
    public int TotalPatients { get; init; }
    public int TotalDoctors { get; init; }
    public int TotalAppointments { get; init; }
    public int AppointmentsToday { get; init; }
    public int TotalStaff { get; init; }
    public int TotalDepartments { get; init; }
    public int TotalAdmissions { get; init; }
    public int CompletedAppointments { get; init; }
    public int PendingAppointments { get; init; }
    public decimal TotalEarnings { get; init; }
    public decimal OutstandingBalance { get; init; }
    public IReadOnlyList<Appointment> UpcomingAppointments { get; init; } = Array.Empty<Appointment>();
    public IReadOnlyList<Patient> NewPatients { get; init; } = Array.Empty<Patient>();
    public IReadOnlyList<DoctorSummary> TopDoctors { get; init; } = Array.Empty<DoctorSummary>();
    public IReadOnlyList<ChartPoint> AppointmentStatistics { get; init; } = Array.Empty<ChartPoint>();
    public IReadOnlyList<ChartPoint> RevenueStatistics { get; init; } = Array.Empty<ChartPoint>();
    public IReadOnlyList<DashboardTrendPoint> AppointmentTrend { get; init; } = Array.Empty<DashboardTrendPoint>();
    public IReadOnlyList<DepartmentDistributionPoint> DepartmentDistribution { get; init; } = Array.Empty<DepartmentDistributionPoint>();
    public IReadOnlyList<DashboardDoctor> DashboardDoctors { get; init; } = Array.Empty<DashboardDoctor>();
    public IReadOnlyList<DashboardActivity> RecentActivities { get; init; } = Array.Empty<DashboardActivity>();
    public int AppointmentRange { get; init; } = 7;
    public decimal PatientChangePercent { get; init; }
    public decimal DoctorChangePercent { get; init; }
    public decimal AppointmentChangePercent { get; init; }
    public decimal EarningsChangePercent { get; init; }
}

public sealed record DoctorSummary(int Id, string Name, string Specialty, int AppointmentCount, bool IsActive);
public sealed record ChartPoint(string Label, decimal Value);
public sealed record DashboardTrendPoint(string Label, int Value);
public sealed record DepartmentDistributionPoint(string Name, int PatientCount, int Percentage);
public sealed record DashboardDoctor(int Id, string Name, string Specialty, int AppointmentCount, bool IsActive, string PhotoUrl);
public sealed record DashboardActivity(string Type, string Title, string Detail, DateTime OccurredAt);

public sealed class DoctorsPageViewModel
{
    public IReadOnlyList<DoctorCardViewModel> Doctors { get; init; } = Array.Empty<DoctorCardViewModel>();
    public IReadOnlyList<string> Specialties { get; init; } = Array.Empty<string>();
    public int ActiveDoctors { get; init; }
    public int SpecialtyCount { get; init; }
    public int AvailableDoctors { get; init; }
    public int TotalDoctors { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalPages => (int)Math.Ceiling(TotalDoctors / (double)PageSize);
    public string? Search { get; init; }
    public string? Specialty { get; init; }
    public bool? Active { get; init; }
}

public sealed class DoctorCardViewModel
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Specialty { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Phone { get; init; } = "Not provided";
    public string Email { get; init; } = "Not provided";
    public string LicenseNumber { get; init; } = "Not provided";
    public bool IsActive { get; init; }
    public int AppointmentCount { get; init; }
    public string PhotoUrl { get; init; } = string.Empty;
}

public static class DoctorPhotoCatalog
{
    private static readonly string[] Photos =
    [
        "https://images.unsplash.com/photo-1559839734-2b71ea197ec2?auto=format&fit=crop&w=640&q=85",
        "https://images.unsplash.com/photo-1612349317150-e413f6a5b16d?auto=format&fit=crop&w=640&q=85",
        "https://images.unsplash.com/photo-1594824476967-48c8b964273f?auto=format&fit=crop&w=640&q=85",
        "https://images.unsplash.com/photo-1537368910025-700350fe46c7?auto=format&fit=crop&w=640&q=85",
        "https://images.unsplash.com/photo-1582750433449-648ed127bb54?auto=format&fit=crop&w=640&q=85",
        "https://images.unsplash.com/photo-1622253692010-333f2da6031d?auto=format&fit=crop&w=640&q=85"
    ];

    public static string ForDoctor(int id)
    {
        // The entity has no image column in the existing schema. These are presentation fallbacks;
        // doctor data and identity continue to come exclusively from the database.
        var index = Math.Abs(id) % Photos.Length;
        return Photos[index];
    }
}

public sealed class PaymentViewModel
{
    public int InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Method { get; set; } = "Card";
}
