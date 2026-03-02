namespace StudentApplication1.Controllers
{
    using global::StudentApplication1.Data;
    using global::StudentApplication1.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CourseController(ApplicationDbContext context) => _context = context;

        [HttpPost] // Create course
        public async Task<IActionResult> Create(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return Ok(course);
        }

        [HttpGet] // View course list
        public async Task<IActionResult> GetAll() => Ok(await _context.Courses.ToListAsync());

        [HttpPut("{id}")] // Edit course
        public async Task<IActionResult> Update(int id, Course course)
        {
            if (id != course.Id) return BadRequest();
            _context.Entry(course).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}