using System.Collections.Generic;
using System.Threading.Tasks;
using Lab5Api.Data;
using Lab5Api.DTOs;
using Lab5Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab5Api.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentsController : ControllerBase
    {
        private readonly StudentDbContext _context;

        public StudentsController(StudentDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Student>>> GetStudents()
        {
            return await _context.Students
                .Include(x => x.PassedExams)
                .ThenInclude(x => x.Exam)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudent(int id)
        {
            var student = await _context.Students
                .Include(x => x.PassedExams)
                .ThenInclude(x => x.Exam)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            return student;
        }

        [HttpPost]
        public async Task<ActionResult<Student>> CreateStudent(CreateStudentDto dto)
        {
            var student = new Student
            {
                StudentNumber = dto.StudentNumber,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                YearOfAdmission = dto.YearOfAdmission
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
        }

        [HttpPost("{studentId}/passed-exams")]
        public async Task<ActionResult> AddPassedExam(int studentId, CreatePassedExamDto dto)
        {
            if (dto.Grade < 6 || dto.Grade > 10)
            {
                return BadRequest("Grade must be between 6 and 10.");
            }

            var studentExists = await _context.Students.AnyAsync(x => x.Id == studentId);

            if (!studentExists)
            {
                return NotFound("Student not found.");
            }

            var examExists = await _context.Exams.AnyAsync(x => x.Id == dto.ExamId);

            if (!examExists)
            {
                return NotFound("Exam not found.");
            }

            var passedExam = new PassedExam
            {
                StudentId = studentId,
                ExamId = dto.ExamId,
                Grade = dto.Grade
            };

            _context.PassedExams.Add(passedExam);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
