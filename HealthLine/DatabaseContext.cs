using HealthLine.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthLine
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {
        }

        public DbSet<Hospital> Hospitals => Set<Hospital>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<StaffProfile> StaffProfiles => Set<StaffProfile>();
        public DbSet<StaffSchedule> StaffSchedules => Set<StaffSchedule>();
        public DbSet<PatientProfile> PatientProfiles => Set<PatientProfile>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<QueueEntry> QueueEntries => Set<QueueEntry>();
        public DbSet<QueueEntryLog> QueueEntryLogs => Set<QueueEntryLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Hospital>().Property(x => x.CreatedAt).HasDefaultValueSql("now()");
            modelBuilder.Entity<Account>().Property(x => x.CreatedAt).HasDefaultValueSql("now()");
            modelBuilder.Entity<StaffProfile>().Property(x => x.CreatedAt).HasDefaultValueSql("now()");
            modelBuilder.Entity<PatientProfile>().Property(x => x.CreatedAt).HasDefaultValueSql("now()");
            modelBuilder.Entity<Department>().Property(x => x.CreatedAt).HasDefaultValueSql("now()");
            modelBuilder.Entity<QueueEntry>().Property(x => x.CreatedAt).HasDefaultValueSql("now()");
            modelBuilder.Entity<QueueEntryLog>().Property(x => x.CreatedAt).HasDefaultValueSql("now()");

            modelBuilder.Entity<Hospital>(e =>
            {
                e.HasMany(h => h.StaffProfiles)
                    .WithOne(s => s.Hospital)
                    .HasForeignKey(s => s.HospitalId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasMany(h => h.Departments)
                    .WithOne(d => d.Hospital)
                    .HasForeignKey(d => d.HospitalId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Account>(e =>
            {
                e.HasOne(a => a.StaffProfile)
                    .WithOne(s => s.Account)
                    .HasForeignKey<StaffProfile>(s => s.AccountId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(a => a.PatientProfile)
                    .WithOne(p => p.Account)
                    .HasForeignKey<PatientProfile>(p => p.AccountId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<StaffProfile>(e =>
            {
                e.HasIndex(s => s.AccountId).IsUnique();

                e.HasMany(s => s.Schedules)
                    .WithOne(sc => sc.Staff)
                    .HasForeignKey(sc => sc.StaffId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PatientProfile>(e =>
            {
                e.HasIndex(p => p.AccountId).IsUnique();

                e.HasOne(p => p.WalkInHospital)
                    .WithMany()
                    .HasForeignKey(p => p.WalkInHospitalId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Department>(e =>
            {
                e.HasIndex(d => new { d.HospitalId, d.DepartmentName }).IsUnique();

                e.HasMany(d => d.StaffProfiles)
                    .WithOne(s => s.Department)
                    .HasForeignKey(s => s.DepartmentId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<QueueEntry>(e =>
            {
                e.Property(q => q.QueueDate)
                    .HasDefaultValueSql("(now() at time zone 'Asia/Manila')::date");

                e.HasOne(q => q.Patient)
                    .WithMany(p => p.QueueEntries)
                    .HasForeignKey(q => q.PatientId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(q => q.Department)
                    .WithMany(d => d.QueueEntries)
                    .HasForeignKey(q => q.DepartmentId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(q => q.ServedByStaff)
                    .WithMany()
                    .HasForeignKey(q => q.ServedByStaffId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(q => new { q.DepartmentId, q.QueueDate, q.QueueNumber }).IsUnique();

                e.HasIndex(q => new { q.PatientId, q.DepartmentId })
                    .IsUnique()
                    .HasFilter("queue_status in ('waiting', 'called', 'serving')")
                    .HasDatabaseName("queue_entries_one_active_per_dept");
            });

            modelBuilder.Entity<QueueEntryLog>(e =>
            {
                e.HasOne(l => l.QueueEntry)
                    .WithMany(q => q.Logs)
                    .HasForeignKey(l => l.QueueEntryId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(l => l.Staff)
                    .WithMany()
                    .HasForeignKey(l => l.StaffId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
