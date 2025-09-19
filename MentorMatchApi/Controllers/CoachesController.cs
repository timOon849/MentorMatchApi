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
    public class CoachesController : ControllerBase
    {
        private readonly DataContext _context;

        public CoachesController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCoaches()
        {
            var coaches = await _context.Coach.ToListAsync();
            return new OkObjectResult(new { coaches });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCoach(int id)
        {
            var coach = await _context.Coach
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (coach == null)
                return new NotFoundObjectResult("Коуч не найден");

            return new OkObjectResult(new { coach });
        }

        [HttpGet("direction/{directionId}")]
        public async Task<IActionResult> GetCoachesByDirection(int directionId)
        {
            var coaches = await _context.Coach
                .Where(x => x.DirectionId == directionId)
                .ToListAsync();

            return new OkObjectResult(new { coaches });
        }

        [HttpGet("{id}/students")]
        public async Task<IActionResult> GetCoachStudents(int id)
        {
            var students = await _context.Student
                .Where(x => x.CoachId == id)
                .ToListAsync();

            return new OkObjectResult(new { students });
        }

        [HttpPost("add-student")]
        public async Task<IActionResult> AddStudentToCoach([FromBody] AddStudentRequest request)
        {
            var coach = await _context.Coach
                .Where(x => x.Id == request.CoachId)
                .FirstOrDefaultAsync();

            if (coach == null)
                return new NotFoundObjectResult("Коуч не найден");

            var student = await _context.Student
                .Where(x => x.Id == request.StudentId)
                .FirstOrDefaultAsync();

            if (student == null)
                return new NotFoundObjectResult("Студент не найден");

            if (student.CoachId != null)
                return new BadRequestObjectResult("Студент уже имеет коуча");

            student.CoachId = request.CoachId;
            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true,
                message = "Студент добавлен к коучу"
            });
        }

        [HttpPost("remove-student")]
        public async Task<IActionResult> RemoveStudentFromCoach([FromBody] RemoveStudentRequest request)
        {
            var coach = await _context.Coach
                .Where(x => x.Id == request.CoachId)
                .FirstOrDefaultAsync();

            if (coach == null)
                return new NotFoundObjectResult("Коуч не найден");

            var student = await _context.Student
                .Where(x => x.Id == request.StudentId && x.CoachId == request.CoachId)
                .FirstOrDefaultAsync();

            if (student == null)
                return new NotFoundObjectResult("Студент не найден или не принадлежит этому коучу");

            student.CoachId = null;
            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true,
                message = "Студент удален от коуча"
            });
        }

        [HttpGet("my-profile")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                return new UnauthorizedObjectResult("Неверный токен");

            var coach = await _context.Coach
                .Where(x => x.UserId == userId)
                .FirstOrDefaultAsync();

            if (coach == null)
                return new NotFoundObjectResult("Коуч не найден");

            return new OkObjectResult(new { coach });
        }

        [HttpGet("my-students/coachId")]
        public async Task<IActionResult> GetMyStudents(int userIdClaim)
        {
            var coach = await _context.Coach
                .Where(x => x.Id == userIdClaim)
                .FirstOrDefaultAsync();

            if (coach == null)
                return new NotFoundObjectResult("Коуч не найден");

            var students = await _context.Student
                .Where(x => x.CoachId == coach.Id)
                .ToListAsync();

            return new OkObjectResult(new { students });
        }

        public class AddStudentRequest
        {
            public int CoachId { get; set; }
            public int StudentId { get; set; }
        }

        public class RemoveStudentRequest
        {
            public int CoachId { get; set; }
            public int StudentId { get; set; }
        }
    }
}