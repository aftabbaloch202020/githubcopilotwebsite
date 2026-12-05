using githubcopilotwebsite.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace githubcopilotwebsite.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Admission> Admissions => Set<Admission>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Medicine> Medicines => Set<Medicine>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Staff> Staff => Set<Staff>();
    public DbSet<LaboratoryTest> LaboratoryTests => Set<LaboratoryTest>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Patient>().HasIndex(x => x.MedicalRecordNumber).IsUnique();
        builder.Entity<Invoice>().HasIndex(x => x.InvoiceNumber).IsUnique();
        builder.Entity<Department>().HasIndex(x => x.Name).IsUnique();
        builder.Entity<Staff>().HasIndex(x => x.StaffNumber).IsUnique();
        builder.Entity<LaboratoryTest>().HasIndex(x => x.TestNumber).IsUnique();
        builder.Entity<Payment>().HasIndex(x => x.ReceiptNumber).IsUnique();
        builder.Entity<Patient>().HasMany(x => x.Appointments).WithOne(x => x.Patient).HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Doctor>().HasMany(x => x.Appointments).WithOne(x => x.Doctor).HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Patient>().HasMany(x => x.Admissions).WithOne(x => x.Patient).HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Patient>().HasMany(x => x.Invoices).WithOne(x => x.Patient).HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Department>().HasMany(x => x.Doctors).WithOne(x => x.Department).HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<Department>().HasMany(x => x.Patients).WithOne(x => x.Department).HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<Department>().HasMany(x => x.Appointments).WithOne(x => x.Department).HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<Department>().HasMany(x => x.Admissions).WithOne(x => x.Department).HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<Doctor>().HasMany(x => x.LaboratoryTests).WithOne(x => x.Doctor).HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<Patient>().HasMany(x => x.LaboratoryTests).WithOne(x => x.Patient).HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Invoice>().HasMany(x => x.Payments).WithOne(x => x.Invoice).HasForeignKey(x => x.InvoiceId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Doctor>().HasMany(x => x.Appointments).WithOne(x => x.Doctor).HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Admission>().HasOne(x => x.Doctor).WithMany().HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<Invoice>().Property(x => x.Amount).HasPrecision(18, 2);
        builder.Entity<Invoice>().Property(x => x.PaidAmount).HasPrecision(18, 2);
        builder.Entity<Invoice>().Property(x => x.ConsultationCharges).HasPrecision(18, 2);
        builder.Entity<Invoice>().Property(x => x.LaboratoryCharges).HasPrecision(18, 2);
        builder.Entity<Invoice>().Property(x => x.MedicineCharges).HasPrecision(18, 2);
        builder.Entity<Invoice>().Property(x => x.AdmissionCharges).HasPrecision(18, 2);
        builder.Entity<Medicine>().Property(x => x.UnitPrice).HasPrecision(18, 2);
        builder.Entity<Doctor>().Property(x => x.ConsultationFee).HasPrecision(18, 2);
        builder.Entity<Staff>().Property(x => x.Salary).HasPrecision(18, 2);
        builder.Entity<Payment>().Property(x => x.Amount).HasPrecision(18, 2);
    }
}
