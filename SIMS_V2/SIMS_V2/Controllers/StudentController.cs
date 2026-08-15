using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Interfaces.Security;
using SIMS_V2.Application.Interfaces.Services;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Models;

namespace SIMS_V2.Controllers;

[Authorize(Roles = "User,Student")]
public class StudentController(IUnitOfWork unitOfWork, IStudentService studentService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdText, out var userId))
        {
            return Challenge();
        }

        var student = await unitOfWork.Students.GetByUserIdAsync(userId, cancellationToken);
        if (student is null)
        {
            TempData["Error"] = "Student profile not found for current user.";
            return RedirectToAction("Index", "Home");
        }

        ViewBag.StudentId = student.StudentId;
        ViewBag.StudentName = $"{student.FirstName} {student.LastName}";
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> RegisterCourse(CancellationToken cancellationToken)
    {
        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdText, out var userId))
        {
            return Challenge();
        }

        var student = await unitOfWork.Students.GetByUserIdAsync(userId, cancellationToken);
        if (student is null)
        {
            TempData["Error"] = "Student profile not found for current user.";
            return RedirectToAction("Index", "Home");
        }

        var courses = await unitOfWork.Courses.GetByProgramIdAsync(student.ProgramId, cancellationToken);
        var registeredCourseIds = (await unitOfWork.StudentCourses.GetByStudentIdAsync(student.StudentId, cancellationToken))
            .Select(sc => sc.CourseId)
            .ToHashSet();

        var availableCourses = courses.Where(c => !registeredCourseIds.Contains(c.CourseId)).ToList();
        
        await PopulateSemestersAsync(cancellationToken);
        return View(availableCourses);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterCourse(int courseId, string semester, CancellationToken cancellationToken)
    {
        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdText, out var userId))
        {
            return Challenge();
        }

        var student = await unitOfWork.Students.GetByUserIdAsync(userId, cancellationToken);
        if (student is null)
        {
            TempData["Error"] = "Student profile not found for current user.";
            return RedirectToAction("Index", "Home");
        }

        try
        {
            await studentService.RegisterForCourseAsync(student.StudentId, courseId, semester, cancellationToken);
            TempData["Success"] = "Course registered successfully.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(RegisterCourse));
    }

    [HttpGet]
    public async Task<IActionResult> EnrollClass(CancellationToken cancellationToken)
    {
        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdText, out var userId))
        {
            return Challenge();
        }

        var student = await unitOfWork.Students.GetByUserIdAsync(userId, cancellationToken);
        if (student is null)
        {
            TempData["Error"] = "Student profile not found for current user.";
            return RedirectToAction("Index", "Home");
        }

        var studentCourses = await unitOfWork.StudentCourses.GetByStudentIdAsync(student.StudentId, cancellationToken);
        var enrollments = await studentService.GetEnrollmentsAsync(student.StudentId, cancellationToken);
        var enrolledClassIds = enrollments.Select(e => e.ClassId).ToHashSet();

        var availableClasses = new List<CourseClass>();
        foreach (var sc in studentCourses)
        {
            var classes = await studentService.GetAvailableClassesAsync(sc.CourseId, cancellationToken);
            availableClasses.AddRange(classes.Where(c => !enrolledClassIds.Contains(c.ClassId)));
        }

        foreach (var cls in availableClasses)
        {
            cls.Course = await unitOfWork.Courses.GetByIdAsync(cls.CourseId, cancellationToken);
        }

        return View(availableClasses);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EnrollClass(int classId, CancellationToken cancellationToken)
    {
        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdText, out var userId))
        {
            return Challenge();
        }

        var student = await unitOfWork.Students.GetByUserIdAsync(userId, cancellationToken);
        if (student is null)
        {
            TempData["Error"] = "Student profile not found for current user.";
            return RedirectToAction("Index", "Home");
        }

        try
        {
            await studentService.EnrollInClassAsync(student.StudentId, classId, cancellationToken);
            TempData["Success"] = "Class enrolled successfully.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        catch (KeyNotFoundException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(EnrollClass));
    }

    [HttpGet]
    public async Task<IActionResult> MyEnrollments(CancellationToken cancellationToken)
    {
        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdText, out var userId))
        {
            return Challenge();
        }

        var student = await unitOfWork.Students.GetByUserIdAsync(userId, cancellationToken);
        if (student is null)
        {
            TempData["Error"] = "Student profile not found for current user.";
            return View(new List<Enrollment>());
        }

        var enrollments = await studentService.GetEnrollmentsAsync(student.StudentId, cancellationToken);
        
        foreach (var enrollment in enrollments)
        {
            enrollment.Class = await unitOfWork.Classes.GetByIdAsync(enrollment.ClassId, cancellationToken);
            if (enrollment.Class != null)
            {
                enrollment.Class.Course = await unitOfWork.Courses.GetByIdAsync(enrollment.Class.CourseId, cancellationToken);
            }
            enrollment.Student = student;
        }

        return View(enrollments);
    }

    [HttpGet]
    public async Task<IActionResult> Grades(CancellationToken cancellationToken)
    {
        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdText, out var userId))
        {
            return Challenge();
        }

        var student = await unitOfWork.Students.GetByUserIdAsync(userId, cancellationToken);
        if (student is null)
        {
            TempData["Error"] = "Student profile not found for current user.";
            return View(new List<StudentCourse>());
        }

        var studentCourses = await studentService.GetStudentCoursesAsync(student.StudentId, cancellationToken);
        return View(studentCourses);
    }

    private async Task PopulateSemestersAsync(CancellationToken cancellationToken)
    {
        var semesters = new List<SelectListItem>
        {
            new SelectListItem { Value = "Fall 2024", Text = "Fall 2024" },
            new SelectListItem { Value = "Spring 2025", Text = "Spring 2025" },
            new SelectListItem { Value = "Summer 2025", Text = "Summer 2025" },
            new SelectListItem { Value = "Fall 2025", Text = "Fall 2025" },
            new SelectListItem { Value = "Spring 2026", Text = "Spring 2026" },
            new SelectListItem { Value = "Summer 2026", Text = "Summer 2026" },
            new SelectListItem { Value = "Fall 2026", Text = "Fall 2026" },
            new SelectListItem { Value = "Spring 2027", Text = "Spring 2027" },
            new SelectListItem { Value = "Summer 2027", Text = "Summer 2027" },
            new SelectListItem { Value = "Fall 2027", Text = "Fall 2027" },
            new SelectListItem { Value = "Spring 2028", Text = "Spring 2028" },
            new SelectListItem { Value = "Summer 2028", Text = "Summer 2028" }
        };
        ViewBag.SemesterOptions = semesters;
    }

    [HttpGet]
    public async Task<IActionResult> Profile(CancellationToken cancellationToken)
    {
        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdText, out var userId))
        {
            return Challenge();
        }

        var student = await unitOfWork.Students.GetByUserIdAsync(userId, cancellationToken);
        if (student is null)
        {
            TempData["Error"] = "Student profile not found for current user.";
            return RedirectToAction("Index", "Home");
        }

        var user = await unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        
        var model = new StudentProfileViewModel
        {
            StudentId = student.StudentId,
            FirstName = student.FirstName,
            LastName = student.LastName,
            DateOfBirth = student.DateOfBirth,
            Address = student.Address,
            ProgramId = student.ProgramId,
            Username = user?.Username ?? string.Empty,
            Email = user?.Email ?? string.Empty
        };

        var program = await unitOfWork.AcademicPrograms.GetByIdAsync(student.ProgramId, cancellationToken);
        ViewBag.ProgramName = program?.ProgramName ?? "Unknown";

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> EditProfile(CancellationToken cancellationToken)
    {
        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdText, out var userId))
        {
            return Challenge();
        }

        var student = await unitOfWork.Students.GetByUserIdAsync(userId, cancellationToken);
        if (student is null)
        {
            TempData["Error"] = "Student profile not found for current user.";
            return RedirectToAction("Index", "Home");
        }

        var user = await unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        
        await PopulateProgramsAsync(cancellationToken);
        
        return View(new StudentProfileViewModel
        {
            StudentId = student.StudentId,
            FirstName = student.FirstName,
            LastName = student.LastName,
            DateOfBirth = student.DateOfBirth,
            Address = student.Address,
            ProgramId = student.ProgramId,
            Username = user?.Username ?? string.Empty,
            Email = user?.Email ?? string.Empty
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(StudentProfileViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateProgramsAsync(cancellationToken);
            return View(model);
        }

        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdText, out var userId))
        {
            return Challenge();
        }

        var student = await unitOfWork.Students.GetByUserIdAsync(userId, cancellationToken);
        if (student is null)
        {
            TempData["Error"] = "Student profile not found for current user.";
            return RedirectToAction("Index", "Home");
        }

        var user = await unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            TempData["Error"] = "User not found.";
            return RedirectToAction("Index", "Home");
        }

        student.FirstName = model.FirstName;
        student.LastName = model.LastName;
        student.DateOfBirth = model.DateOfBirth;
        student.Address = model.Address;
        student.ProgramId = model.ProgramId;

        user.Email = model.Email;

        unitOfWork.Students.Update(student);
        unitOfWork.Users.Update(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        TempData["Success"] = "Profile updated successfully.";
        return RedirectToAction(nameof(Profile));
    }

    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdText, out var userId))
        {
            return Challenge();
        }

        var user = await unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            TempData["Error"] = "User not found.";
            return RedirectToAction("Index", "Home");
        }

        var passwordHasher = HttpContext.RequestServices.GetRequiredService<IPasswordHasher>();
        
        if (!passwordHasher.Verify(model.CurrentPassword, user.PasswordHash))
        {
            ModelState.AddModelError(nameof(model.CurrentPassword), "Current password is incorrect.");
            return View(model);
        }

        user.PasswordHash = passwordHasher.Hash(model.NewPassword);
        unitOfWork.Users.Update(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        TempData["Success"] = "Password changed successfully.";
        return RedirectToAction(nameof(Profile));
    }

    private async Task PopulateProgramsAsync(CancellationToken cancellationToken)
    {
        var programs = await unitOfWork.AcademicPrograms.GetAllAsync(cancellationToken);
        ViewBag.ProgramOptions = programs
            .Select(x => new SelectListItem(x.ProgramName, x.ProgramId.ToString()))
            .ToList();
    }
}
