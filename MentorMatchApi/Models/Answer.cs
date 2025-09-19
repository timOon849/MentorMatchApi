using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MentorMatchApi.Models
{
    public class Answer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string AnswerText { get; set; }

        public int Score { get; set; }

        [ForeignKey("Question")]
        public int QuestionId { get; set; }
    }
}