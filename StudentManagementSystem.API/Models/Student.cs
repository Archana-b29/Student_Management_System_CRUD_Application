using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.API.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(16, 100)]
        public int Age { get; set; }

        [Required]
        [StringLength(10)]
        public string Grade { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
