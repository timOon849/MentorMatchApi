using System.ComponentModel.DataAnnotations;

namespace MentorMatchApi.Models
{
    public class Direction
    {
        [Key]
        public int Id { get; set; }
        public string Direction_Name { get; set; }
        public string Direction_Description { get; set; }
    }
}
