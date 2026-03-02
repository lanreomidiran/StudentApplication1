namespace StudentApplication1.Controllers
{
    using global::StudentApplication1.Data;
    using global::StudentApplication1.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    

    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentController(ApplicationDbContext context) => _context = context;

        // Enroll a student (Functional Req: Prevent duplicate enrollment)
        [HttpPost]
        public async Task<IActionResult> Enroll(int studentId, int courseId)
        {
            var exists = await _context.Enrollments
                .AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId);

            if (exists) return BadRequest("Student is already enrolled in this course.");

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrollmentDate = DateTime.Now
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();
            return Ok("Enrollment successful.");
        }

        // View courses a student is enrolled in
        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetStudentCourses(int studentId)
        {
            var registrations = await _context.Enrollments
                .Where(e => e.StudentId == studentId)
                // Join with Courses table to get Titles/Credits
                .Join(_context.Courses,
                      e => e.CourseId,
                      c => c.Id,
                      (e, c) => c)
                .ToListAsync();

            return Ok(registrations);
        }
    }
}