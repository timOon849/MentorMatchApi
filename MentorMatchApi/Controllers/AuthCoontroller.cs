using Microsoft.AspNetCore.Mvc;
using MentorMatchApi.Models;
using MentorMatchApi.Data;
using MentorMatchApi.Services;
using Microsoft.EntityFrameworkCore;

namespace MentorMatchApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly DataContext _context;
        private readonly JwtService _jwtService;

        public AuthController(DataContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.User
                .Where(x => x.Email == request.Email && x.Password == request.Password)
                .FirstOrDefaultAsync();

            if (user == null)
                return new BadRequestObjectResult("Неверные учетные данные");

            var token = _jwtService.GenerateJwtToken(user);

            return new OkObjectResult(new
            {
                user.Id,
                user.Email,
                user.Role,
                Token = token
            });
        }

        [HttpPost("register/student")]
        public async Task<IActionResult> RegisterStudent([FromBody] RegisterStudentRequest request)
        {
            // Проверяем, нет ли пользователя с таким email
            var existingUser = await _context.User
                .Where(x => x.Email == request.Email)
                .FirstOrDefaultAsync();

            if (existingUser != null)
                return new BadRequestObjectResult("Пользователь с таким email уже существует");

            // Создаем пользователя
            var user = new User
            {
                Email = request.Email,
                Password = request.Password,
                Role = "Student"
            };

            _context.User.Add(user);
            await _context.SaveChangesAsync();

            // Создаем студента
            var student = new Student
            {
                UserId = user.Id,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Group = request.Group,
                Year = request.Year,
                CoachId = null
            };

            _context.Student.Add(student);
            await _context.SaveChangesAsync();

            var token = _jwtService.GenerateJwtToken(user);

            return new OkObjectResult(new
            {
                status = true,
                message = "Студент успешно зарегистрирован",
                user.Id,
                user.Email,
                user.Role,
                Token = token,
                studentId = student.Id
            });
        }

        // Убираем авторизацию для регистрации коуча или делаем отдельный метод
        [HttpPost("register/coach")]
        public async Task<IActionResult> RegisterCoach([FromBody] RegisterCoachRequest request)
        {
            // Проверяем, нет ли пользователя с таким email
            var existingUser = await _context.User
                .Where(x => x.Email == request.Email)
                .FirstOrDefaultAsync();

            if (existingUser != null)
                return new BadRequestObjectResult("Пользователь с таким email уже существует");

            // Создаем пользователя
            var user = new User
            {
                Email = request.Email,
                Password = request.Password,
                Role = "Coach"
            };

            _context.User.Add(user);
            await _context.SaveChangesAsync();

            // Создаем коуча
            var coach = new Coach
            {
                UserId = user.Id,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Bio = request.Bio,
                Year = request.Year,
                Group = request.Group,
                DirectionId = request.DirectionId
            };

            _context.Coach.Add(coach);
            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true,
                message = "Коуч успешно зарегистрирован",
                user.Id,
                user.Email,
                user.Role,
                coachId = coach.Id
            });
        }

        public class LoginRequest
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }

        public class RegisterStudentRequest
        {
            public string Email { get; set; }
            public string Password { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Group { get; set; }
            public int Year { get; set; }
        }

        public class RegisterCoachRequest
        {
            public string Email { get; set; }
            public string Password { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Bio { get; set; }
            public int Year { get; set; }
            public string Group { get; set; }
            public int DirectionId { get; set; }
        }
    }
}