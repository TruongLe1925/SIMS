using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SIMS_V2.Application.DTOs.Admin;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Interfaces.Security;
using SIMS_V2.Application.Interfaces.Services;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Models;

namespace SIMS_V2.Controllers;

[Authorize(Roles = "Admin,ADMIN")]
public class AdminStudentController(IAdminService adminService, IUnitOfWork unitOfWork, IPasswordHasher passwordHasher) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var pendingUsers = await adminService.GetPendingUsersAsync(cancellationToken);
        return View(pendingUsers);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HandleApproval(ApprovalRequestDto request, CancellationToken cancellationToken)
    {
        var result = await adminService.HandleUserApprovalAsync(request, cancellationToken);
        return Json(result);
    }

    [HttpGet]
    public async Task<IActionResult> Students(CancellationToken cancellationToken)
    {
        var students = await unitOfWork.Students.GetAllAsync(cancellationToken);
        return View(students);
    }

    [HttpGet]
    public async Task<IActionResult> Lecturers(CancellationToken cancellationToken)
    {
        var allRoles = await unitOfWork.Roles.GetAllAsync(cancellationToken);
        var lecturerRole = allRoles.FirstOrDefault(r =>
            !string.IsNullOrWhiteSpace(r.RoleName) &&
            string.Equals(r.RoleName.Trim(), "Lecturer", StringComparison.OrdinalIgnoreCase));

        if (lecturerRole is null)
        {
            return View(Array.Empty<User>());
        }

        var lecturers = await unitOfWork.Users.FindAsync(u => u.RoleId == lecturerRole.RoleId, cancellationToken);
        return View(lecturers);
    }

    [HttpGet]
    public IActionResult CreateLecturer()
    {
        return View(new LecturerFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateLecturer(LecturerFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Password is required.");
            return View(model);
        }

        var lecturerRole = await GetRoleByNameAsync("Lecturer", cancellationToken);
        if (lecturerRole is null)
        {
            lecturerRole = new Role { RoleName = "Lecturer" };
            await unitOfWork.Roles.AddAsync(lecturerRole, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var existingByUsername = await unitOfWork.Users.FindAsync(u => u.Username == model.Username.Trim(), cancellationToken);
        if (existingByUsername.Count > 0)
        {
            ModelState.AddModelError(nameof(model.Username), "Username already exists.");
            return View(model);
        }

        var existingByEmail = await unitOfWork.Users.FindAsync(u => u.Email == model.Email.Trim(), cancellationToken);
        if (existingByEmail.Count > 0)
        {
            ModelState.AddModelError(nameof(model.Email), "Email already exists.");
            return View(model);
        }

        var user = new User
        {
            Username = model.Username.Trim(),
            Email = model.Email.Trim(),
            PasswordHash = passwordHasher.Hash(model.Password),
            RoleId = lecturerRole.RoleId,
            IsActive = model.IsActive
        };

        await unitOfWork.Users.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var instructor = new Instructor
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            Email = model.Email.Trim(),
            Department = model.Department,
            UserId = user.UserId
        };

        await unitOfWork.Instructors.AddAsync(instructor, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        TempData["Success"] = "Lecturer created successfully.";
        return RedirectToAction(nameof(Lecturers));
    }

    [HttpGet]
    public async Task<IActionResult> EditLecturer(int id, CancellationToken cancellationToken)
    {
        var lecturer = await unitOfWork.Users.GetByIdAsync(id, cancellationToken);
        if (lecturer is null)
        {
            return NotFound();
        }

        var lecturerRole = await GetRoleByNameAsync("Lecturer", cancellationToken);
        if (lecturerRole is null || lecturer.RoleId != lecturerRole.RoleId)
        {
            return NotFound();
        }

        var instructor = await unitOfWork.Instructors.GetByUserIdAsync(id, cancellationToken);

        return View(new LecturerFormViewModel
        {
            UserId = lecturer.UserId,
            Username = lecturer.Username,
            Email = lecturer.Email,
            FirstName = instructor?.FirstName ?? string.Empty,
            LastName = instructor?.LastName ?? string.Empty,
            Department = instructor?.Department,
            IsActive = lecturer.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditLecturer(LecturerFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var lecturer = await unitOfWork.Users.GetByIdAsync(model.UserId, cancellationToken);
        if (lecturer is null)
        {
            return NotFound();
        }

        var existingByUsername = await unitOfWork.Users.FindAsync(u => u.Username == model.Username.Trim() && u.UserId != model.UserId, cancellationToken);
        if (existingByUsername.Count > 0)
        {
            ModelState.AddModelError(nameof(model.Username), "Username already exists.");
            return View(model);
        }

        var existingByEmail = await unitOfWork.Users.FindAsync(u => u.Email == model.Email.Trim() && u.UserId != model.UserId, cancellationToken);
        if (existingByEmail.Count > 0)
        {
            ModelState.AddModelError(nameof(model.Email), "Email already exists.");
            return View(model);
        }

        lecturer.Username = model.Username.Trim();
        lecturer.Email = model.Email.Trim();
        lecturer.IsActive = model.IsActive;

        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            lecturer.PasswordHash = passwordHasher.Hash(model.Password);
        }

        unitOfWork.Users.Update(lecturer);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var instructor = await unitOfWork.Instructors.GetByUserIdAsync(model.UserId, cancellationToken);
        if (instructor is not null)
        {
            instructor.FirstName = model.FirstName;
            instructor.LastName = model.LastName;
            instructor.Email = model.Email.Trim();
            instructor.Department = model.Department;
            unitOfWork.Instructors.Update(instructor);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        TempData["Success"] = "Lecturer updated successfully.";
        return RedirectToAction(nameof(Lecturers));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteLecturer(int id, CancellationToken cancellationToken)
    {
        var lecturer = await unitOfWork.Users.GetByIdAsync(id, cancellationToken);
        if (lecturer is null)
        {
            return NotFound();
        }

        var lecturerRole = await GetRoleByNameAsync("Lecturer", cancellationToken);
        if (lecturerRole is null || lecturer.RoleId != lecturerRole.RoleId)
        {
            return NotFound();
        }

        var instructor = await unitOfWork.Instructors.GetByUserIdAsync(id, cancellationToken);
        if (instructor is not null)
        {
            unitOfWork.Instructors.Remove(instructor);
        }

        unitOfWork.Users.Remove(lecturer);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        TempData["Success"] = "Lecturer deleted successfully.";
        return RedirectToAction(nameof(Lecturers));
    }

    [HttpGet]
    public async Task<IActionResult> StudentDetails(int id, bool onlyEnrolled = false, CancellationToken cancellationToken = default)
    {
        var student = await unitOfWork.Students.GetByIdAsync(id, cancellationToken);
        if (student is null)
        {
            return NotFound();
        }

        var program = await unitOfWork.AcademicPrograms.GetByIdAsync(student.ProgramId, cancellationToken);
        var studentCourses = await unitOfWork.StudentCourses.FindAsync(sc => sc.StudentId == id, cancellationToken);
        var courseIds = studentCourses.Select(sc => sc.CourseId).Distinct().ToList();
        var courses = courseIds.Count == 0
            ? new List<Course>()
            : (await unitOfWork.Courses.FindAsync(c => courseIds.Contains(c.CourseId), cancellationToken)).ToList();

        var courseMap = courses.ToDictionary(c => c.CourseId);

        var allCourses = studentCourses.Select(sc =>
        {
            courseMap.TryGetValue(sc.CourseId, out var course);
            return new StudentCourseDetailViewModel
            {
                    StudentCourseId = sc.StudentCourseId,
                CourseId = sc.CourseId,
                CourseName = course?.CourseName ?? "Unknown course",
                Credits = course?.Credits ?? 0,
                Price = course?.Price ?? 0,
                Semester = sc.Semester,
                Grade = sc.Grade,
                Status = sc.Status
            };
        }).ToList();

        var displayedCourses = onlyEnrolled
            ? allCourses.Where(c => string.Equals(c.Status?.Trim(), "ENROLLED", StringComparison.OrdinalIgnoreCase)).ToList()
            : allCourses;

        var model = new StudentDetailsViewModel
        {
            Student = student,
            ProgramName = program?.ProgramName,
            EnrolledCourses = displayedCourses,
            OnlyEnrolledFilter = onlyEnrolled,
            TotalRegisteredTuition = allCourses.Sum(c => c.Price),
            TotalDisplayedTuition = displayedCourses.Sum(c => c.Price)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkCompleted(int studentCourseId, int studentId, bool onlyEnrolled = false, CancellationToken cancellationToken = default)
    {
        var studentCourse = await unitOfWork.StudentCourses.GetByIdAsync(studentCourseId, cancellationToken);
        if (studentCourse is null)
        {
            TempData["Error"] = "Enrollment record was not found.";
            return RedirectToAction(nameof(StudentDetails), new { id = studentId, onlyEnrolled });
        }

        studentCourse.Status = "COMPLETED";
        unitOfWork.StudentCourses.Update(studentCourse);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        TempData["Success"] = "Course status updated to COMPLETED.";
        return RedirectToAction(nameof(StudentDetails), new { id = studentId, onlyEnrolled });
    }

    [HttpGet]
    public async Task<IActionResult> CreateStudent(CancellationToken cancellationToken)
    {
        await PopulateProgramsAsync(cancellationToken);
        return View(new Student());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateStudent(Student student, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateProgramsAsync(cancellationToken);
            return View(student);
        }

        await unitOfWork.Students.AddAsync(student, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Students));
    }

    [HttpGet]
    public async Task<IActionResult> EditStudent(int id, CancellationToken cancellationToken)
    {
        var student = await unitOfWork.Students.GetByIdAsync(id, cancellationToken);
        if (student is null)
        {
            return NotFound();
        }

        await PopulateProgramsAsync(cancellationToken);
        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditStudent(Student student, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateProgramsAsync(cancellationToken);
            return View(student);
        }

        unitOfWork.Students.Update(student);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Students));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteStudent(int id, CancellationToken cancellationToken)
    {
        var student = await unitOfWork.Students.GetByIdAsync(id, cancellationToken);
        if (student is null)
        {
            return NotFound();
        }

        unitOfWork.Students.Remove(student);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Students));
    }

    private async Task<Role?> GetRoleByNameAsync(string roleName, CancellationToken cancellationToken)
    {
        var allRoles = await unitOfWork.Roles.GetAllAsync(cancellationToken);
        return allRoles.FirstOrDefault(r =>
            !string.IsNullOrWhiteSpace(r.RoleName) &&
            string.Equals(r.RoleName.Trim(), roleName, StringComparison.OrdinalIgnoreCase));
    }

    private async Task PopulateProgramsAsync(CancellationToken cancellationToken)
    {
        var programs = await unitOfWork.AcademicPrograms.GetAllAsync(cancellationToken);
        ViewBag.ProgramOptions = programs
            .Select(x => new SelectListItem(x.ProgramName, x.ProgramId.ToString()))
            .ToList();
    }
}
