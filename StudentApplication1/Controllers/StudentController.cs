namespace StudentApplication1.Controllers
{
    using global::StudentApplication1.Data;
    using global::StudentApplication1.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    
    namespace StudentApplication1.Controllers
    {
        [ApiController]
        [Route("api/[controller]")]
        public class StudentController : ControllerBase
        {
            private readonly ApplicationDbContext _context;

            public StudentController(ApplicationDbContext context)
            {
                _context = context;
            }

            // Functional Req: Create student
            [HttpPost]
            public async Task<IActionResult> Create(Student student)
            {
                _context.Students.Add(student);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
            }

            // Functional Req: View student list
            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                return Ok(await _context.Students.ToListAsync());
            }

            // Functional Req: View student details
            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(int id)
            {
                var student = await _context.Students.FindAsync(id);
                if (student == null) return NotFound();
                return Ok(student);
            }

            // Functional Req: Edit student
            [HttpPut("{id}")]
            public async Task<IActionResult> Update(int id, Student student)
            {
                if (id != student.Id) return BadRequest("ID mismatch");

                _context.Entry(student).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(id)) return NotFound();
                    throw;
                }

                return NoContent();
            }

            private bool StudentExists(int id)
            {
                return _context.Students.Any(e => e.Id == id);
            }
        }
    }
}