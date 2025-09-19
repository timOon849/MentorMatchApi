using Microsoft.AspNetCore.Mvc;
using MentorMatchApi.Models;
using MentorMatchApi.Data;
using Microsoft.EntityFrameworkCore;

namespace MentorMatchApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestsController : ControllerBase
    {
        private readonly DataContext _context;

        public TestsController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("direction/{directionId}")]
        public async Task<IActionResult> GetTestByDirection(int directionId)
        {
            var test = await _context.Test
                .Where(x => x.DirectionId == directionId)
                .FirstOrDefaultAsync();

            if (test == null)
                return new NotFoundObjectResult("Тест не найден");

            return new OkObjectResult(new { test });
        }

        [HttpPost("submit")]
        public async Task<IActionResult> SubmitTest([FromBody] TestSubmission submission)
        {
            var student = await _context.Student.Where(x => x.Id == submission.StudentId).FirstOrDefaultAsync();
            if (student == null)
                return new NotFoundObjectResult("Студент не найден");

            var test = await _context.Test.Where(x => x.Id == submission.TestId).FirstOrDefaultAsync();
            if (test == null)
                return new NotFoundObjectResult("Тест не найден");

            int totalScore = submission.Answers.Sum(a => a.Score);

            var result = new StudentTestResult
            {
                StudentId = submission.StudentId,
                TestId = submission.TestId,
                CompletionDate = DateTime.UtcNow,
                TotalScore = totalScore,
                RecommendedDirectionId = test.DirectionId
            };

            _context.StudentTestResult.Add(result);
            await _context.SaveChangesAsync();

            var coaches = await _context.Coach
                .Where(x => x.DirectionId == test.DirectionId)
                .ToListAsync();

            return new OkObjectResult(new
            {
                status = true,
                totalScore,
                recommendedDirectionId = test.DirectionId,
                coaches
            });
        }

        public class TestSubmission
        {
            public int StudentId { get; set; }
            public int TestId { get; set; }
            public List<AnswerSubmission> Answers { get; set; }
        }

        public class AnswerSubmission
        {
            public int QuestionId { get; set; }
            public int AnswerId { get; set; }
            public int Score { get; set; }
        }
    }
}