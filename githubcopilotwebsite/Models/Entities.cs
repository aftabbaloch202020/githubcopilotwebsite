using System.ComponentModel.DataAnnotations;

namespace githubcopilotwebsite.Models;

public enum AppointmentStatus { Scheduled, Completed, Cancelled, NoShow }
public enum AdmissionStatus { Admitted, Discharged }
public enum PaymentStatus { Pending, PartiallyPaid, Paid }
public enum EmploymentStatus { Active, Inactive, OnLeave }
public enum LaboratoryStatus { Ordered, InProgress, Completed, Cancelled }

public class Patient
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string MedicalRecordNumber { get; set; } = string.Empty;
    [Required, StringLength(80)] public string FirstName { get; set; } = string.Empty;
    [Required, StringLength(80)] public string LastName { get; set; } = string.Empty;
    [Required, DataType(DataType.Date)] public DateTime DateOfBirth { get; set; }
    [Required, StringLength(20)] public string Gender { get; set; } = string.Empty;
    [Phone, StringLength(30)] public string? Phone { get; set; }
    [EmailAddress, StringLength(120)] public string? Email { get; set; }
    [StringLength(250)] public string? Address { get; set; }
    [StringLength(80)] public string? EmergencyContact { get; set; }
    [StringLength(30)] public string? EmergencyPhone { get; set; }
    [StringLength(10)] public string? BloodGroup { get; set; }
    [StringLength(2000)] public string? MedicalHistory { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<Admission> Admissions { get; set; } = new List<Admission>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public ICollection<LaboratoryTest> LaboratoryTests { get; set; } = new List<LaboratoryTest>();
}

public class Doctor
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string FirstName { get; set; } = string.Empty;
    [Required, StringLength(80)] public string LastName { get; set; } = string.Empty;
    [Required, StringLength(100)] public string Specialty { get; set; } = string.Empty;
    [Phone, StringLength(30)] public string? Phone { get; set; }
    [EmailAddress, StringLength(120)] public string? Email { get; set; }
    [StringLength(30)] public string? LicenseNumber { get; set; }
    [StringLength(500)] public string? Qualifications { get; set; }
    [Range(0, 100)] public int? YearsOfExperience { get; set; }
    [Range(0, 1000000)] public decimal? ConsultationFee { get; set; }
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<LaboratoryTest> LaboratoryTests { get; set; } = new List<LaboratoryTest>();
}

public class Appointment
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;
    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
    [Required] public DateTime ScheduledAt { get; set; }
    [StringLength(500)] public string? Reason { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
    [StringLength(1000)] public string? Notes { get; set; }
}

public class Admission
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;
    public int? DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
    [Required, StringLength(30)] public string Ward { get; set; } = string.Empty;
    [Required, StringLength(20)] public string BedNumber { get; set; } = string.Empty;
    public DateTime AdmittedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DischargedAt { get; set; }
    [StringLength(1000)] public string? Diagnosis { get; set; }
    public AdmissionStatus Status { get; set; } = AdmissionStatus.Admitted;
}

public class Invoice
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;
    [Required, StringLength(30)] public string InvoiceNumber { get; set; } = string.Empty;
    [StringLength(250)] public string? Description { get; set; }
    [Range(0, 100000000)] public decimal Amount { get; set; }
    [Range(0, 100000000)] public decimal PaidAmount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
    [Range(0, 100000000)] public decimal ConsultationCharges { get; set; }
    [Range(0, 100000000)] public decimal LaboratoryCharges { get; set; }
    [Range(0, 100000000)] public decimal MedicineCharges { get; set; }
    [Range(0, 100000000)] public decimal AdmissionCharges { get; set; }
    [StringLength(40)] public string? PaymentMethod { get; set; }
    public DateTime? PaidAt { get; set; }
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

public class Medicine
{
    public int Id { get; set; }
    [Required, StringLength(120)] public string Name { get; set; } = string.Empty;
    [StringLength(80)] public string? Category { get; set; }
    [StringLength(80)] public string? Dosage { get; set; }
    [Range(0, 1000000)] public int StockQuantity { get; set; }
    [Range(0, 1000000)] public decimal UnitPrice { get; set; }
    [DataType(DataType.Date)] public DateTime? ExpiryDate { get; set; }
    [StringLength(120)] public string? Manufacturer { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Department
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    [StringLength(500)] public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    public ICollection<Patient> Patients { get; set; } = new List<Patient>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<Admission> Admissions { get; set; } = new List<Admission>();
}

public class Staff
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string StaffNumber { get; set; } = string.Empty;
    [Required, StringLength(80)] public string FirstName { get; set; } = string.Empty;
    [Required, StringLength(80)] public string LastName { get; set; } = string.Empty;
    [Required, StringLength(100)] public string Designation { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
    [Phone, StringLength(30)] public string? Phone { get; set; }
    [EmailAddress, StringLength(120)] public string? Email { get; set; }
    public DateTime JoiningDate { get; set; } = DateTime.UtcNow;
    [Range(0, 100000000)] public decimal? Salary { get; set; }
    public EmploymentStatus Status { get; set; } = EmploymentStatus.Active;
}

public class LaboratoryTest
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string TestNumber { get; set; } = string.Empty;
    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;
    public int? DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
    [Required, StringLength(120)] public string TestName { get; set; } = string.Empty;
    [StringLength(80)] public string? Category { get; set; }
    public DateTime TestDate { get; set; } = DateTime.UtcNow;
    [StringLength(2000)] public string? Result { get; set; }
    public LaboratoryStatus Status { get; set; } = LaboratoryStatus.Ordered;
}

public class Payment
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public Invoice Invoice { get; set; } = null!;
    [Required, StringLength(30)] public string ReceiptNumber { get; set; } = string.Empty;
    [Range(0.01, 100000000)] public decimal Amount { get; set; }
    [Required, StringLength(40)] public string Method { get; set; } = "Cash";
    public DateTime PaidAt { get; set; } = DateTime.UtcNow;
}
