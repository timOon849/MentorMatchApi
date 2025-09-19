using Microsoft.AspNetCore.Mvc;
using MentorMatchApi.Models;
using MentorMatchApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace MentorMatchApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly DataContext _context;

        public StudentsController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _context.Student.ToListAsync();
            return new OkObjectResult(new { students });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudent(int id)
        {
            var student = await _context.Student
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (student == null)
                return new NotFoundObjectResult("Студент не найден");

            return new OkObjectResult(new { student });
        }

        [HttpPost("request-coach/{studentId}/{coachId}")]
        public async Task<IActionResult> RequestCoach(int studentId, int coachId)
        {
            if (studentId == null)
                return new UnauthorizedObjectResult("Доступ запрещен");

            var student = await _context.Student
                .Where(x => x.Id == studentId)
                .FirstOrDefaultAsync();

            if (student == null)
                return new NotFoundObjectResult("Студент не найден");

            if (student.CoachId != null)
                return new BadRequestObjectResult("У вас уже есть коуч");

            var coach = await _context.Coach
                .Where(x => x.Id == coachId)
                .FirstOrDefaultAsync();

            if (coach == null)
                return new NotFoundObjectResult("Коуч не найден");

            return new OkObjectResult(new
            {
                status = true,
                message = "Запрос отправлен коучу",
                coachName = $"{coach.FirstName} {coach.LastName}"
            });
        }

        [HttpGet("my-coach/{studentId}")]
        public async Task<IActionResult> GetMyCoach(int studentId)
        {
            if (studentId == null)
                return new UnauthorizedObjectResult("Доступ запрещен");

            var student = await _context.Student
                .Where(x => x.Id == studentId)
                .FirstOrDefaultAsync();

            if (student == null || student.CoachId == null)
                return new NotFoundObjectResult("Коуч не назначен");

            var coach = await _context.Coach
                .Where(x => x.Id == student.CoachId)
                .FirstOrDefaultAsync();

            if (coach == null)
                return new NotFoundObjectResult("Коуч не найден");

            return new OkObjectResult(new { coach });
        }

        [HttpGet("my-profile/{userIdClaim}")]
        public async Task<IActionResult> GetMyProfile(int userIdClaim)
        {
            var student = await _context.Student
                .Where(x => x.UserId == userIdClaim)
                .FirstOrDefaultAsync();

            if (student == null)
                return new NotFoundObjectResult("Студент не найден");

            return new OkObjectResult(new { student });
        }

        [HttpPost("leave-coach/{studentId}")]
        public async Task<IActionResult> LeaveCoach(int studentId)
        {
            if (studentId == null)
                return new UnauthorizedObjectResult("Доступ запрещен");

            var student = await _context.Student
                .Where(x => x.Id == studentId)
                .FirstOrDefaultAsync();

            if (student == null)
                return new NotFoundObjectResult("Студент не найден");

            if (student.CoachId == null)
                return new BadRequestObjectResult("У вас нет коуча");

            student.CoachId = null;
            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true,
                message = "Вы покинули коуча"
            });
        }

        private async Task<int?> GetCurrentStudentId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                return null;

            var student = await _context.Student
                .Where(x => x.UserId == userId)
                .FirstOrDefaultAsync();

            return student?.Id;
        }
    }
}