using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Interfaces.Services;
using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Controllers;

[Authorize(Roles = "Lecturer")]
public class LecturerController(IUnitOfWork unitOfWork, ILecturerService lecturerService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdText, out var userId))
        {
            return Challenge();
        }

        var instructor = await unitOfWork.Instructors.GetByUserIdAsync(userId, cancellationToken);
        if (instructor is null)
        {
            TempData["Error"] = "Instructor profile not found for current user.";
            return RedirectToAction("Index", "Home");
        }

        ViewBag.InstructorId = instructor.InstructorId;
        ViewBag.InstructorName = $"{instructor.FirstName} {instructor.LastName}";
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> AllStudents(CancellationToken cancellationToken)
    {
        var students = await lecturerService.GetAllStudentsAsync(cancellationToken);
        return View(students);
    }

    [HttpGet]
    public async Task<IActionResult> MyStudents(CancellationToken cancellationToken)
    {
        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdText, out var userId))
        {
            return Challenge();
        }

        var instructor = await unitOfWork.Instructors.GetByUserIdAsync(userId, cancellationToken);
        if (instructor is null)
        {
            TempData["Error"] = "Instructor profile not found for current user.";
            return View(new List<Student>());
        }

        var students = await lecturerService.GetStudentsByInstructorIdAsync(instructor.InstructorId, cancellationToken);
        return View(students);
    }

    [HttpGet]
    public async Task<IActionResult> MyClasses(CancellationToken cancellationToken)
    {
        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdText, out var userId))
        {
            return Challenge();
        }

        var instructor = await unitOfWork.Instructors.GetByUserIdAsync(userId, cancellationToken);
        if (instructor is null)
        {
            TempData["Error"] = "Instructor profile not found for current user.";
            return View(new List<CourseClass>());
        }

        var classes = await lecturerService.GetClassesByInstructorIdAsync(instructor.InstructorId, cancellationToken);
        
        foreach (var cls in classes)
        {
            cls.Course = await unitOfWork.Courses.GetByIdAsync(cls.CourseId, cancellationToken);
        }

        return View(classes);
    }

    [HttpGet]
    public async Task<IActionResult> CreateClass(CancellationToken cancellationToken)
    {
        await PopulateCoursesAsync(cancellationToken);
        PopulateSemestersAsync();
        return View(new CourseClass());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateClass(CourseClass courseClass, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCoursesAsync(cancellationToken);
            PopulateSemestersAsync();
            return View(courseClass);
        }

        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdText, out var userId))
        {
            return Challenge();
        }

        var instructor = await unitOfWork.Instructors.GetByUserIdAsync(userId, cancellationToken);
        if (instructor is null)
        {
            TempData["Error"] = "Instructor profile not found for current user.";
            await PopulateCoursesAsync(cancellationToken);
            PopulateSemestersAsync();
            return View(courseClass);
        }

        courseClass.InstructorId = instructor.InstructorId;
        await lecturerService.CreateClassAsync(courseClass, cancellationToken);
        return RedirectToAction(nameof(MyClasses));
    }

    [HttpGet]
    public async Task<IActionResult> EditClass(int id, CancellationToken cancellationToken)
    {
        var cls = await unitOfWork.Classes.GetByIdAsync(id, cancellationToken);
        if (cls is null)
        {
            return NotFound();
        }

        await PopulateCoursesAsync(cancellationToken);
        PopulateSemestersAsync();
        return View(cls);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditClass(int id, CourseClass courseClass, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCoursesAsync(cancellationToken);
            PopulateSemestersAsync();
            return View(courseClass);
        }

        await lecturerService.UpdateClassAsync(id, courseClass, cancellationToken);
        return RedirectToAction(nameof(MyClasses));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteClass(int id, CancellationToken cancellationToken)
    {
        await lecturerService.DeleteClassAsync(id, cancellationToken);
        return RedirectToAction(nameof(MyClasses));
    }

    [HttpGet]
    public async Task<IActionResult> ClassStudents(int classId, CancellationToken cancellationToken)
    {
        var enrollments = await lecturerService.GetEnrollmentsByClassIdAsync(classId, cancellationToken);
        var cls = await unitOfWork.Classes.GetByIdAsync(classId, cancellationToken);
        
        ViewBag.ClassId = classId;
        ViewBag.ClassCode = cls?.ClassCode ?? "Unknown";
        
        foreach (var enrollment in enrollments)
        {
            enrollment.Student = await unitOfWork.Students.GetByIdAsync(enrollment.StudentId, cancellationToken);
        }

        return View(enrollments);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GradeStudent(int enrollmentId, double grade, CancellationToken cancellationToken)
    {
        try
        {
            await lecturerService.GradeStudentAsync(enrollmentId, grade, cancellationToken);
            TempData["Success"] = "Grade updated successfully.";
        }
        catch (KeyNotFoundException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(ClassStudents), new { classId = Request.Form["classId"] });
    }

    private async Task PopulateCoursesAsync(CancellationToken cancellationToken)
    {
        var courses = await unitOfWork.Courses.GetAllAsync(cancellationToken);
        ViewBag.CourseOptions = courses
            .Select(c => new SelectListItem(c.CourseName, c.CourseId.ToString()))
            .ToList();
    }

    private void PopulateSemestersAsync()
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
}
