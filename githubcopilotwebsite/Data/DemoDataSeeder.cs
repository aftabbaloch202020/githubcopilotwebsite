using githubcopilotwebsite.Models;
using Microsoft.EntityFrameworkCore;

namespace githubcopilotwebsite.Data;

public static class DemoDataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        var departmentNames = new[] { "Cardiology", "Emergency Care", "Pediatrics", "Neurology", "Orthopedics", "Radiology", "General Medicine", "Women’s Health" };
        var departments = new List<Department>();
        foreach (var name in departmentNames)
        {
            var department = await db.Departments.SingleOrDefaultAsync(x => x.Name == name);
            if (department is null) { department = new Department { Name = name, Description = $"{name} clinical services" }; db.Departments.Add(department); }
            departments.Add(department);
        }
        await db.SaveChangesAsync();

        var doctorFirstNames = new[] { "Amelia", "Liam", "Sofia", "Noah", "Maya", "Oliver", "Ava", "Ethan", "Isla", "Lucas", "Nora", "Henry" };
        var specialties = new[] { "Cardiologist", "Emergency Physician", "Pediatrician", "Neurologist", "Orthopedic Surgeon", "Radiologist", "General Physician", "Gynecologist", "Cardiologist", "Neurologist", "Pediatrician", "Radiologist" };
        var doctors = new List<Doctor>();
        for (var i = 0; i < doctorFirstNames.Length; i++)
        {
            var email = $"demo.doctor{i + 1}@medicare.local";
            var doctor = await db.Doctors.SingleOrDefaultAsync(x => x.Email == email);
            if (doctor is null)
            {
                doctor = new Doctor { FirstName = doctorFirstNames[i], LastName = new[] { "Morgan", "Bennett", "Reyes", "Carter", "Patel", "Brooks" }[i % 6], Specialty = specialties[i], Email = email, Phone = $"+1 555 010 {i + 101:0000}", LicenseNumber = $"DEMO-LIC-{i + 1:000}", Qualifications = "MD, Board Certified", YearsOfExperience = 5 + i, ConsultationFee = 100 + i * 15, DepartmentId = departments[i % departments.Count].Id, IsActive = i != 10 };
                db.Doctors.Add(doctor);
            }
            doctors.Add(doctor);
        }
        await db.SaveChangesAsync();

        var patientFirstNames = new[] { "Sarah", "Daniel", "Grace", "James", "Mia", "Michael", "Layla", "David", "Chloe", "Benjamin", "Ella", "Alexander", "Aria", "William", "Zoe", "Matthew", "Lily", "Joseph", "Emma", "Samuel", "Sofia", "Jack", "Hannah", "Owen", "Amara", "Leo", "Nina", "Adam", "Clara", "Isaac" };
        var patientLastNames = new[] { "Khan", "Rossi", "Williams", "Chen", "Johnson", "Garcia", "Wilson", "Brown", "Davis", "Miller" };
        var patients = new List<Patient>();
        for (var i = 0; i < patientFirstNames.Length; i++)
        {
            var mrn = $"DEMO-MRN-{i + 1:000}";
            var patient = await db.Patients.SingleOrDefaultAsync(x => x.MedicalRecordNumber == mrn);
            if (patient is null)
            {
                patient = new Patient { MedicalRecordNumber = mrn, FirstName = patientFirstNames[i], LastName = patientLastNames[i % patientLastNames.Length], DateOfBirth = DateTime.Today.AddYears(-(20 + i % 55)).AddDays(i), Gender = i % 3 == 0 ? "Female" : i % 3 == 1 ? "Male" : "Other", Phone = $"+1 555 020 {i + 101:0000}", Email = $"demo.patient{i + 1}@medicare.local", Address = $"{100 + i} Care Avenue", EmergencyContact = $"Emergency Contact {i + 1}", EmergencyPhone = $"+1 555 030 {i + 101:0000}", BloodGroup = new[] { "A+", "B+", "O+", "AB+" }[i % 4], MedicalHistory = i % 4 == 0 ? "Routine follow-up required." : "No significant history recorded.", RegisteredAt = DateTime.UtcNow.AddDays(-i), CreatedAt = DateTime.UtcNow.AddDays(-i), DepartmentId = departments[i % departments.Count].Id };
                db.Patients.Add(patient);
            }
            patients.Add(patient);
        }
        await db.SaveChangesAsync();

        for (var i = 0; i < 40; i++)
        {
            var reason = $"DEMO-APPOINTMENT-{i + 1:000}";
            if (!await db.Appointments.AnyAsync(x => x.Reason == reason)) db.Appointments.Add(new Appointment { PatientId = patients[i % patients.Count].Id, DoctorId = doctors[i % doctors.Count].Id, DepartmentId = departments[i % departments.Count].Id, ScheduledAt = DateTime.Today.AddDays((i % 21) - 7).AddHours(8 + i % 9), Reason = reason, Notes = "Fictional demonstration appointment.", Status = i % 9 == 0 ? AppointmentStatus.Cancelled : i % 5 == 0 ? AppointmentStatus.Completed : AppointmentStatus.Scheduled });
        }
        for (var i = 0; i < 20; i++)
        {
            var diagnosis = $"[DEMO-{i + 1:000}] Routine observation";
            if (!await db.Admissions.AnyAsync(x => x.Diagnosis == diagnosis)) db.Admissions.Add(new Admission { PatientId = patients[i].Id, DoctorId = doctors[i % doctors.Count].Id, DepartmentId = departments[i % departments.Count].Id, Ward = $"Ward {(i % 4) + 1}", BedNumber = $"{100 + i}", AdmittedAt = DateTime.UtcNow.AddDays(-i - 1), DischargedAt = i % 3 == 0 ? DateTime.UtcNow.AddDays(-i + 1) : null, Diagnosis = diagnosis, Status = i % 3 == 0 ? AdmissionStatus.Discharged : AdmissionStatus.Admitted });
        }
        for (var i = 0; i < 15; i++)
        {
            var number = $"DEMO-STAFF-{i + 1:000}";
            if (!await db.Staff.AnyAsync(x => x.StaffNumber == number)) db.Staff.Add(new Staff { StaffNumber = number, FirstName = new[] { "Olivia", "William", "Emily", "Robert", "Victoria" }[i % 5], LastName = patientLastNames[(i + 2) % patientLastNames.Length], Designation = new[] { "Registered Nurse", "Pharmacist", "Care Coordinator", "Lab Technician" }[i % 4], DepartmentId = departments[i % departments.Count].Id, Phone = $"+1 555 040 {i + 101:0000}", Email = $"demo.staff{i + 1}@medicare.local", JoiningDate = DateTime.Today.AddMonths(-6 - i), Status = i % 8 == 0 ? EmploymentStatus.OnLeave : EmploymentStatus.Active });
        }
        for (var i = 0; i < 20; i++)
        {
            var number = $"DEMO-LAB-{i + 1:000}";
            if (!await db.LaboratoryTests.AnyAsync(x => x.TestNumber == number)) db.LaboratoryTests.Add(new LaboratoryTest { TestNumber = number, PatientId = patients[(i + 3) % patients.Count].Id, DoctorId = doctors[i % doctors.Count].Id, TestName = new[] { "Complete Blood Count", "Lipid Panel", "Chest X-Ray", "Metabolic Panel" }[i % 4], Category = new[] { "Hematology", "Chemistry", "Imaging" }[i % 3], TestDate = DateTime.UtcNow.AddDays(-i), Status = i % 4 == 0 ? LaboratoryStatus.Completed : LaboratoryStatus.InProgress, Result = i % 4 == 0 ? "Within expected range." : null });
        }
        for (var i = 0; i < 20; i++)
        {
            var number = $"DEMO-INV-{i + 1:000}";
            if (!await db.Invoices.AnyAsync(x => x.InvoiceNumber == number)) { var amount = 150 + i * 35; var paid = i % 3 == 0 ? amount : i % 3 == 1 ? amount / 2 : 0; db.Invoices.Add(new Invoice { InvoiceNumber = number, PatientId = patients[i].Id, Description = "Fictional demonstration services", Amount = amount, PaidAmount = paid, ConsultationCharges = amount * .4m, LaboratoryCharges = amount * .2m, MedicineCharges = amount * .15m, AdmissionCharges = amount * .25m, PaymentMethod = paid > 0 ? "Card" : null, PaidAt = paid > 0 ? DateTime.UtcNow.AddDays(-i) : null, Status = paid == 0 ? PaymentStatus.Pending : paid == amount ? PaymentStatus.Paid : PaymentStatus.PartiallyPaid, IssuedAt = DateTime.UtcNow.AddDays(-i) }); }
        }
        for (var i = 0; i < 20; i++)
        {
            var name = new[] { "Amoxicillin", "Paracetamol", "Metformin", "Lisinopril", "Atorvastatin", "Omeprazole", "Azithromycin", "Ibuprofen" }[i % 8];
            var uniqueName = $"{name} {i + 1}";
            if (!await db.Medicines.AnyAsync(x => x.Name == uniqueName)) db.Medicines.Add(new Medicine { Name = uniqueName, Category = new[] { "Antibiotic", "Analgesic", "Cardiovascular", "Gastrointestinal" }[i % 4], Dosage = i % 2 == 0 ? "500 mg" : "250 mg", Manufacturer = $"Fictional Pharma {i % 5 + 1}", StockQuantity = i % 6 == 0 ? 5 : 20 + i * 3, UnitPrice = 8 + i * 1.25m, ExpiryDate = DateTime.Today.AddMonths(3 + i), IsActive = true });
        }
        await db.SaveChangesAsync();
    }
}
