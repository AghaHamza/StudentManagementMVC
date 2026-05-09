using System.ComponentModel.DataAnnotations;

namespace MyFirstMVC.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Student Name")]
        public string Name { get; set; }

        [Required]
        [Range(0, 100, ErrorMessage = "Marks must be between 0 and 100")]
        public int Marks { get; set; }

        [Required]
        [StringLength(50)]
        public string City { get; set; }

        // Computed property (not stored in database)
        public string Status
        {
            get
            {
                return Marks >= 50 ? "Passed" : "Failed";
            }
        }
        public string Grade
        {
            get
            {
                if (Marks >= 80) return "A";
                if (Marks >= 70) return "B";
                if (Marks >= 60) return "C";
                if (Marks >= 50) return "D";
                return "F";
            }
        }
    }
}