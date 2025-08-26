using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ClinicCare.Infrastructure.Entities.Core;
using ClinicCare.Infrastructure.Entities.Linking;
using ClinicCare.Infrastructure.Entities.Ops;
using ClinicCare.Infrastructure.Entities.Payments;
using ClinicCare.Infrastructure.Entities.Scheduling;
using ClinicCare.Infrastructure.Entities.Users;
using ClinicCare.Infrastructure.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClinicCare.Infrastructure.Data
{
    public class ClinicDbContext : DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();

        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Specialization> Specializations => Set<Specialization>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();
        public DbSet<Feedback> Feedbacks => Set<Feedback>();

        public DbSet<DoctorAvailableSlot> DoctorAvailableSlots => Set<DoctorAvailableSlot>();
        public DbSet<DoctorSchedule> DoctorSchedules => Set<DoctorSchedule>();

        public DbSet<Payment> Payments => Set<Payment>();

        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<ScheduledJob> ScheduledJobs => Set<ScheduledJob>();

        public DbSet<DoctorService> DoctorServices => Set<DoctorService>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ===== Users & Roles =====
            modelBuilder.Entity<User>(e =>
            {
                e.HasIndex(x => x.Email).IsUnique();
                e.Property(x => x.FullName).HasMaxLength(150).IsRequired();
                e.Property(x => x.Email).HasMaxLength(150).IsRequired();
            });

            modelBuilder.Entity<Role>(e =>
            {
                e.HasIndex(x => x.Name).IsUnique();
                e.Property(x => x.Name).HasMaxLength(50).IsRequired();
            });

            modelBuilder.Entity<UserRole>(e =>
            {
                e.HasKey(x => new { x.UserId, x.RoleId });
                e.HasOne(x => x.User).WithMany(u => u.UserRoles).HasForeignKey(u => u.UserId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Role).WithMany(u => u.UserRoles).HasForeignKey(u => u.RoleId).OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Specialization =====
            modelBuilder.Entity<Specialization>(e =>
            {
                e.HasIndex(x => x.Name).IsUnique();
                e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            });

            // ===== Doctor =====
            modelBuilder.Entity<Doctor>(e =>
            {
                e.HasOne(d => d.User).WithOne(u => u.Doctor).HasForeignKey<Doctor>(d => d.UserId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(d => d.Specialization).WithMany(s => s.Doctors).HasForeignKey(d => d.SpecializationId).OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Patient =====
            modelBuilder.Entity<Patient>(e =>
            {
                e.HasOne(p => p.User).WithOne(u => u.Patient).HasForeignKey<Patient>(p => p.UserId).OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Service =====
            modelBuilder.Entity<Service>(e =>
            {
                e.HasIndex(x => x.Name).IsUnique();
                e.Property(x => x.Price).HasPrecision(18, 2);
                e.Property(x => x.DurationInMinutes).HasDefaultValue(30);
            });

            // ===== DoctorService (M:N) =====
            modelBuilder.Entity<DoctorService>(e =>
            {
                e.HasKey(x => new { x.DoctorId, x.ServiceId });
                e.HasOne(x => x.Doctor).WithMany(d => d.DoctorServices).HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Service).WithMany(s => s.DoctorServices).HasForeignKey(x => x.ServiceId).OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Appointment =====
            modelBuilder.Entity<Appointment>(e =>
            {
                e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
                e.HasOne(a => a.Doctor).WithMany(d => d.Appointments).HasForeignKey(a => a.DoctorId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(a => a.Patient).WithMany(p => p.Appointments).HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(a => a.Service).WithMany(s => s.Appointments).HasForeignKey(a => a.ServiceId).OnDelete(DeleteBehavior.Restrict);

                // Tránh trùng y hệt (đơn giản): 1 bác sĩ, ngày, giờ bắt đầu là duy nhất
                e.HasIndex(a => new { a.DoctorId, a.AppointmentDate, a.StartTime }).IsUnique();
            });

            // ===== MedicalRecord 1-1 Appointment =====
            modelBuilder.Entity<MedicalRecord>(e =>
            {
                e.HasIndex(x => x.AppointmentId).IsUnique();
                e.HasOne(x => x.Appointment).WithOne(a => a.MedicalRecord).HasForeignKey<MedicalRecord>(x => x.AppointmentId).OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Feedback 1-1 Appointment =====
            modelBuilder.Entity<Feedback>(e =>
            {
                e.HasIndex(x => x.AppointmentId).IsUnique();
                e.Property(x => x.Rating).IsRequired();
                e.HasCheckConstraint("CK_Feedback_Rating", "[Rating] BETWEEN 1 AND 5");
                e.HasOne(x => x.Appointment).WithOne(a => a.Feedback).HasForeignKey<Feedback>(x => x.AppointmentId).OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Scheduling =====
            modelBuilder.Entity<DoctorAvailableSlot>(e =>
            {
                e.HasOne(s => s.Doctor).WithMany(d => d.AvailableSlots).HasForeignKey(s => s.DoctorId).OnDelete(DeleteBehavior.Restrict);
                e.HasCheckConstraint("CK_AvailableSlot_DayOfWeek", "[DayOfWeek] BETWEEN 0 AND 6");
                e.HasCheckConstraint("CK_AvailableSlot_Time", "[StartTime] < [EndTime]");
            });

            modelBuilder.Entity<DoctorSchedule>(e =>
            {
                e.HasOne(s => s.Doctor).WithMany(d => d.Schedules).HasForeignKey(s => s.DoctorId).OnDelete(DeleteBehavior.Restrict);
                e.HasCheckConstraint("CK_DoctorSchedule_Time", "[StartTime] < [EndTime]");
                e.HasIndex(s => new { s.DoctorId, s.Date }).IsUnique(); // 1 bản ghi/ ngày/ bác sĩ
            });

            // ===== Payment 1-1 Appointment =====
            modelBuilder.Entity<Payment>(e =>
            {
                e.Property(x => x.Amount).HasPrecision(18, 2);
                e.Property(x => x.Method).HasConversion<string>().HasMaxLength(20);
                e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
                e.HasOne(p => p.Appointment).WithOne(a => a.Payment).HasForeignKey<Payment>(p => p.AppointmentId).OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Notification =====
            modelBuilder.Entity<Notification>(e =>
            {
                e.HasOne(n => n.User).WithMany(u => u.Notifications).HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Restrict);
            });

            // ===== AuditLog =====
            modelBuilder.Entity<AuditLog>(e =>
            {
                e.HasOne(l => l.User).WithMany().HasForeignKey(l => l.UserId).OnDelete(DeleteBehavior.NoAction);
            });
        }
    }
}
