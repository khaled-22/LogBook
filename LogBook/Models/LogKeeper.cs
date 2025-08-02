using System.ComponentModel.DataAnnotations;

namespace LogBook.Models
{
    public class LogKeeper
    {
        [Key]
        public int Id { get; set; }
        public  required string Title { get; set; }
        public string? Description { get; set; }
        [Required]
        public DateTime DateCreated { get; set; }

    }
}
