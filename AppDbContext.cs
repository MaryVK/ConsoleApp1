using System;
using System.Collections.Generic;
using System.Text;
using ConsoleApp1.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFCoreFluentApi
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentPassport> StudentPassports { get; set; }
        public DbSet<Group> Groups { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=EFCoreLessonDB;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Student>()           // управление таблицей через modelBuilder
                                                     //.HasIndex(nameof(Student.Email))
                .HasIndex(s => s.Email)
                .IsUnique();

            modelBuilder.Entity<Student>(b =>
            {
                b.HasIndex(s => s.Email).IsUnique();
                b.Property(s => s.Schoolarship).HasColumnType("decimal(6,2)");
                b.Property(s => s.RegistrationDT).HasDefaultValueSql("GETDATE()");
                // BirthDate DATE NOT NULL CHECK (BirthDate < GATDATE())
                //b.ToTable(t => t.HasCheckConstraint("CK_BirthDate", "[BirthDate] < GETDATE()"));
                //b.ToTable(t => t.HasCheckConstraint("CK_StudentEmail", "[Email] LIKE '%@%"));

                b.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_BirthDate", "[BirthDate] < GETDATE()");
                    t.HasCheckConstraint("CK_StudentEmail", "[Email] LIKE '%@%'");
                    StringBuilder attendanceListBuilder = new StringBuilder();
                    //string attendanceForms = "";
                    foreach (var item in Enum.GetNames<AttendanceForm>())
                    {
                        attendanceListBuilder.Append($"'{item}',");
                        //attendanceForms += $"'{item}', ";
                    }
                    attendanceListBuilder = attendanceListBuilder.Remove(attendanceListBuilder.Length - 1, 1);
                    //attendanceForms = attendanceForms.Remove(attendanceForms.Length - 1);
                    t.HasCheckConstraint("CK_StudentAttendanceForm", "[AttendanceForm] IN ('Offline','Online', 'Hybrid')");
                });

                b.HasOne(s => s.Passport).WithOne(p => p.Student).HasForeignKey<StudentPassport>(propa => propa.StudentId);
            });

            modelBuilder.Entity<Group>(b =>
            {
                b.HasIndex(g => g.Name).IsUnique();
                b.HasMany(g => g.Students).WithOne(s => s.Group).HasForeignKey(s => s.GroupId);
            });

            modelBuilder.Entity<Teacher>(b =>
            {
                b.HasMany(t => t.Subjects).WithMany(s => s.Teachers)
                .UsingEntity(j => j.ToTable("TeachersSubjects"));
            });

            //  1 а)

            modelBuilder.Entity<Group>(b =>
            {
                b.Property(g => g.Name)
                 .HasMaxLength(10)
                 .IsRequired();
                b.HasMany(g => g.Students)
                .WithOne(s => s.Group).HasForeignKey(s => s.GroupId);
            });

            // 1 b)

            modelBuilder.Entity<Student>(b =>
            {
                b.Property(s => s.FirstName)
                  .HasMaxLength(50)
                  .IsRequired();
                b.HasIndex(s => s.Email)
                  .IsUnique();
                b.Property(s => s.Schoolarship)
                 .HasColumnType("decimal(6,2)");
                b.HasOne(s => s.Group)
                 .WithMany(g => g.Students)
                 .HasForeignKey(s => s.GroupId);
                b.HasOne(s => s.Passport)
                 .WithOne(p => p.Student)
                 .HasForeignKey<StudentPassport>(p => p.StudentId);
            });

            modelBuilder.Entity<StudentPassport>(b =>
            {
                b.Property(p => p.Number)
                 .HasMaxLength(9)
                 .IsRequired();
            });

            modelBuilder.Entity<Teacher>(b =>
            {
                b.Property(t => t.Salary)
                .HasColumnType("decimal(8,2)")
                .HasDefaultValue(25000);
                b.HasMany(t => t.Subjects)
                .WithMany(s => s.Teachers);
            });

            modelBuilder.Entity<Subject>(b =>
            {
                b.Property(t => t.Name)
                .HasMaxLength(50)
                .IsRequired();
            });

        }
    }
}