using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SIMS_V2.Application.DTOs.Admin;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Interfaces.Services;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Models;

namespace SIMS_V2.Controllers;

[Authorize(Roles = "Admin,ADMIN")]
public class AdminStudentController(IAdminService adminService, IUnitOfWork unitOfWork) : Controller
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

    private async Task PopulateProgramsAsync(CancellationToken cancellationToken)
    {
        var programs = await unitOfWork.AcademicPrograms.GetAllAsync(cancellationToken);
        ViewBag.ProgramOptions = programs
            .Select(x => new SelectListItem(x.ProgramName, x.ProgramId.ToString()))
            .ToList();
    }
}
