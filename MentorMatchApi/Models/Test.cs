using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MentorMatchApi.Models
{
    public class Test
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string TestName { get; set; }

        [ForeignKey("Direction")]
        public int DirectionId { get; set; }
    }
}