using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Models;

namespace SIMS_V2.Controllers;

[Authorize]
public class CourseController(IUnitOfWork unitOfWork) : Controller
{
    [Authorize(Roles = "User,Student")]
    [HttpGet]
    public async Task<IActionResult> Available(CancellationToken cancellationToken)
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
            return View(new List<Course>());
        }

        var courses = await unitOfWork.Courses.GetByProgramIdAsync(student.ProgramId, cancellationToken);
        ViewBag.ProgramId = student.ProgramId;
        return View(courses);
    }

    [Authorize(Roles = "User,Student")]
    [HttpGet]
    public async Task<IActionResult> MyCourses(CancellationToken cancellationToken)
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
            return View(new StudentDetailsViewModel());
        }

        var studentCourses = await unitOfWork.StudentCourses.FindAsync(sc => sc.StudentId == student.StudentId, cancellationToken);
        var courseIds = studentCourses.Select(sc => sc.CourseId).Distinct().ToList();
        var courses = courseIds.Count == 0
            ? new List<Course>()
            : (await unitOfWork.Courses.FindAsync(c => courseIds.Contains(c.CourseId), cancellationToken)).ToList();

        var courseMap = courses.ToDictionary(c => c.CourseId);
        var details = studentCourses.Select(sc =>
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

        var model = new StudentDetailsViewModel
        {
            Student = student,
            EnrolledCourses = details,
            TotalRegisteredTuition = details.Sum(x => x.Price),
            TotalDisplayedTuition = details.Sum(x => x.Price)
        };

        return View(model);
    }

    [Authorize(Roles = "Admin,ADMIN,Lecturer")]
    [HttpGet]
    public async Task<IActionResult> Manage(CancellationToken cancellationToken)
    {
        var courses = await unitOfWork.Courses.GetAllAsync(cancellationToken);
        return View(courses);
    }

    [Authorize(Roles = "Admin,ADMIN,Lecturer")]
    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        await PopulateProgramsAsync(cancellationToken);
        return View(new Course());
    }

    [Authorize(Roles = "Admin,ADMIN,Lecturer")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course course, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateProgramsAsync(cancellationToken);
            return View(course);
        }

        await unitOfWork.Courses.AddAsync(course, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Manage));
    }

    [Authorize(Roles = "Admin,ADMIN,Lecturer")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var course = await unitOfWork.Courses.GetByIdAsync(id, cancellationToken);
        if (course is null)
        {
            return NotFound();
        }

        await PopulateProgramsAsync(cancellationToken);
        return View(course);
    }

    [Authorize(Roles = "Admin,ADMIN,Lecturer")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Course course, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateProgramsAsync(cancellationToken);
            return View(course);
        }

        unitOfWork.Courses.Update(course);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Manage));
    }

    [Authorize(Roles = "Admin,ADMIN,Lecturer")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var course = await unitOfWork.Courses.GetByIdAsync(id, cancellationToken);
        if (course is null)
        {
            return NotFound();
        }

        unitOfWork.Courses.Remove(course);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Manage));
    }

    private async Task PopulateProgramsAsync(CancellationToken cancellationToken)
    {
        var programs = await unitOfWork.AcademicPrograms.GetAllAsync(cancellationToken);
        ViewBag.ProgramOptions = programs
            .Select(x => new SelectListItem(x.ProgramName, x.ProgramId.ToString()))
            .ToList();
    }
}
