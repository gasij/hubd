using hubd.Data;
using hubd.models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace hubd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }
        public class TaskCompletionRequest
        {
            public string? Notes { get; set; }
        }

        // GET: api/students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
        {
            try
            {
                return await _context.Students.ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database error: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/students/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            return student;
        }

        // POST: api/students
        [HttpPost]
        public async Task<ActionResult<Student>> PostStudent(Student student)
        {
            student.CreatedAt = DateTime.UtcNow;
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
        }

        // PUT: api/students/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStudent(int id, Student student)
        {
            if (id != student.Id)
            {
                return BadRequest();
            }

            // Получаем существующего студента из базы
            var existingStudent = await _context.Students.FindAsync(id);
            if (existingStudent == null)
            {
                return NotFound();
            }

            // Обновляем только необходимые поля, сохраняя данные о выполнении задачи
            existingStudent.FirstName = student.FirstName;
            existingStudent.LastName = student.LastName;
            existingStudent.Patronymic = student.Patronymic;
            existingStudent.GroupNumber = student.GroupNumber;
            existingStudent.RequestDescription = student.RequestDescription;

            // Поля выполнения задачи обновляем только если они явно переданы
            if (student.IsTaskCompleted != existingStudent.IsTaskCompleted)
            {
                existingStudent.IsTaskCompleted = student.IsTaskCompleted;
                existingStudent.TaskCompletedAt = student.IsTaskCompleted ? DateTime.UtcNow : null;
            }

            if (!string.IsNullOrEmpty(student.TaskCompletionNotes))
            {
                existingStudent.TaskCompletionNotes = student.TaskCompletionNotes;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // PUT: api/students/5/complete
        [HttpPut("{id}/complete")]
        public async Task<IActionResult> CompleteStudentTask(int id, [FromBody] TaskCompletionRequest request)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            student.IsTaskCompleted = true;
            student.TaskCompletedAt = DateTime.UtcNow;
            student.TaskCompletionNotes = request.Notes;

            _context.Entry(student).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // PUT: api/students/5/reset
        [HttpPut("{id}/reset")]
        public async Task<IActionResult> ResetStudentTask(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            student.IsTaskCompleted = false;
            student.TaskCompletedAt = null;
            student.TaskCompletionNotes = null;

            _context.Entry(student).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/students/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.Id == id);
        }
    }

    // Модель для запроса завершения задачи
    public class TaskCompletionRequest
    {
        public string? Notes { get; set; }
    }
}