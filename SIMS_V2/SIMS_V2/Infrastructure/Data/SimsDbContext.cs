using Microsoft.EntityFrameworkCore;
using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Infrastructure.Data;

public class SimsDbContext(DbContextOptions<SimsDbContext> options) : DbContext(options)
{
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<AcademicProgram> AcademicPrograms => Set<AcademicProgram>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<StudentCourse> StudentCourses => Set<StudentCourse>();
    public DbSet<Instructor> Instructors => Set<Instructor>();
    public DbSet<CourseClass> Classes => Set<CourseClass>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("ROLES");
            entity.HasKey(x => x.RoleId);
            entity.Property(x => x.RoleName).HasMaxLength(50).IsRequired();

            entity.HasData(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "User" },
                new Role { RoleId = 3, RoleName = "Lecturer" });
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("USERS");
            entity.HasKey(x => x.UserId);
            entity.Property(x => x.Username).HasMaxLength(50).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(255).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(100).IsRequired();
            entity.Property(x => x.IsActive).HasDefaultValue(true);

            entity.HasIndex(x => x.Username).IsUnique();
            entity.HasIndex(x => x.Email).IsUnique();

            entity.HasOne(x => x.Role)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AcademicProgram>(entity =>
        {
            entity.ToTable("ACADEMIC_PROGRAMS");
            entity.HasKey(x => x.ProgramId);
            entity.Property(x => x.ProgramName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Description).HasColumnType("text");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("STUDENTS");
            entity.HasKey(x => x.StudentId);
            entity.Property(x => x.FirstName).HasMaxLength(50).IsRequired();
            entity.Property(x => x.LastName).HasMaxLength(50).IsRequired();
            entity.Property(x => x.DateOfBirth).HasColumnType("date");
            entity.Property(x => x.Address).HasMaxLength(255);

            entity.HasOne(x => x.Program)
                .WithMany(x => x.Students)
                .HasForeignKey(x => x.ProgramId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.User)
                .WithMany(x => x.Students)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("COURSES");
            entity.HasKey(x => x.CourseId);
            entity.Property(x => x.CourseName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Credits).IsRequired();
            entity.Property(x => x.Price).HasPrecision(18, 2).IsRequired();

            entity.HasOne(x => x.Program)
                .WithMany(x => x.Courses)
                .HasForeignKey(x => x.ProgramId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StudentCourse>(entity =>
        {
            entity.ToTable("STUDENT_COURSES");
            entity.HasKey(x => x.StudentCourseId);
            entity.Property(x => x.Semester).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(20);

            entity.HasOne(x => x.Student)
                .WithMany(x => x.StudentCourses)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Course)
                .WithMany(x => x.StudentCourses)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("ORDERS");
            entity.HasKey(x => x.OrderId);
            entity.Property(x => x.OrderDate).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");
            entity.Property(x => x.TotalAmount).HasPrecision(18, 2).IsRequired();
            entity.Property(x => x.OrderStatus).HasMaxLength(50).IsRequired();

            entity.HasOne(x => x.Student)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.ToTable("ORDER_DETAILS");
            entity.HasKey(x => x.OrderDetailId);
            entity.Property(x => x.UnitPrice).HasPrecision(18, 2).IsRequired();

            entity.HasOne(x => x.Order)
                .WithMany(x => x.OrderDetails)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Course)
                .WithMany(x => x.OrderDetails)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("PAYMENTS");
            entity.HasKey(x => x.PaymentId);
            entity.Property(x => x.PaymentDate).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");
            entity.Property(x => x.PaymentMethod).HasMaxLength(50).IsRequired();
            entity.Property(x => x.AmountPaid).HasPrecision(18, 2).IsRequired();
            entity.Property(x => x.PaymentStatus).HasMaxLength(50).IsRequired();

            entity.HasOne(x => x.Order)
                .WithMany(x => x.Payments)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Instructor>(entity =>
        {
            entity.ToTable("INSTRUCTORS");
            entity.HasKey(x => x.InstructorId);
            entity.Property(x => x.FirstName).HasMaxLength(50).IsRequired();
            entity.Property(x => x.LastName).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Department).HasMaxLength(100);

            entity.HasIndex(x => x.Email).IsUnique();
            entity.HasIndex(x => x.UserId).IsUnique();

            entity.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<CourseClass>(entity =>
        {
            entity.ToTable("CLASSES");
            entity.HasKey(x => x.ClassId);
            entity.Property(x => x.ClassCode).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Semester).HasMaxLength(20).IsRequired();
            entity.Property(x => x.MaxCapacity).HasDefaultValue(40);

            entity.HasIndex(x => x.ClassCode).IsUnique();

            entity.HasOne(x => x.Course)
                .WithMany(x => x.Classes)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Instructor)
                .WithMany(x => x.Classes)
                .HasForeignKey(x => x.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.ToTable("ENROLLMENTS");
            entity.HasKey(x => x.EnrollmentId);
            entity.Property(x => x.EnrollmentDate).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");
            entity.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("Enrolled");

            entity.HasIndex(x => new { x.StudentId, x.ClassId }).IsUnique();

            entity.HasOne(x => x.Student)
                .WithMany(x => x.Enrollments)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Class)
                .WithMany(x => x.Enrollments)
                .HasForeignKey(x => x.ClassId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
