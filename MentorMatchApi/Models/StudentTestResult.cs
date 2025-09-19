using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MentorMatchApi.Models
{
    public class StudentTestResult
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }

        [ForeignKey("Test")]
        public int TestId { get; set; }

        public DateTime CompletionDate { get; set; }
        public int TotalScore { get; set; }

        [ForeignKey("Direction")]
        public int RecommendedDirectionId { get; set; }
    }
}