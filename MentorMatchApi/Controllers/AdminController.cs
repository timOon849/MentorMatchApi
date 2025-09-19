using Microsoft.AspNetCore.Mvc;
using MentorMatchApi.Models;
using MentorMatchApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace MentorMatchApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly DataContext _context;

        public AdminController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("all-users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.User.ToListAsync();
            return new OkObjectResult(new { users });
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUser(int userId)
        {
            var user = await _context.User
                .Where(x => x.Id == userId)
                .FirstOrDefaultAsync();

            if (user == null)
                return new NotFoundObjectResult("Пользователь не найден");

            object profile = null;
            if (user.Role == "Coach")
            {
                profile = await _context.Coach
                    .Where(x => x.UserId == userId)
                    .FirstOrDefaultAsync();
            }
            else if (user.Role == "Student")
            {
                profile = await _context.Student
                    .Where(x => x.UserId == userId)
                    .FirstOrDefaultAsync();
            }

            return new OkObjectResult(new { user, profile });
        }

        [HttpPost("assign-student-to-coach")]
        public async Task<IActionResult> AssignStudentToCoach([FromBody] AssignRequest request)
        {
            var student = await _context.Student
                .Where(x => x.Id == request.StudentId)
                .FirstOrDefaultAsync();

            if (student == null)
                return new NotFoundObjectResult("Студент не найден");

            var coach = await _context.Coach
                .Where(x => x.Id == request.CoachId)
                .FirstOrDefaultAsync();

            if (coach == null)
                return new NotFoundObjectResult("Коуч не найден");

            student.CoachId = request.CoachId;
            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true,
                message = "Студент назначен коучу"
            });
        }

        [HttpPost("remove-student-from-coach")]
        public async Task<IActionResult> RemoveStudentFromCoach([FromBody] RemoveRequest request)
        {
            var student = await _context.Student
                .Where(x => x.Id == request.StudentId)
                .FirstOrDefaultAsync();

            if (student == null)
                return new NotFoundObjectResult("Студент не найден");

            if (student.CoachId != request.CoachId)
                return new BadRequestObjectResult("Студент не принадлежит этому коучу");

            student.CoachId = null;
            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true,
                message = "Студент удален от коуча"
            });
        }

        public class AssignRequest
        {
            public int StudentId { get; set; }
            public int CoachId { get; set; }
        }

        public class RemoveRequest
        {
            public int StudentId { get; set; }
            public int CoachId { get; set; }
        }
    }
}