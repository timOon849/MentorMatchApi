using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MentorMatchApi.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }

        public string Group { get; set; }
        public int Year { get; set; }

        [ForeignKey("Coach")]
        public int? CoachId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
    }
}