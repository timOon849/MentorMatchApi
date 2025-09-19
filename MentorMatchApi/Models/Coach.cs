using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MentorMatchApi.Models
{
    public class Coach
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }

        public string Bio { get; set; }
        public int Year { get; set; }
        public string Group { get; set; }

        [ForeignKey("Direction")]
        public int DirectionId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
    }
}