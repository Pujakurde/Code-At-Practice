using System.ComponentModel.DataAnnotations;

namespace CRUDOperationDemo.Models
{
    public class Student
    {

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 to 100.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please select the gender.")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(250, ErrorMessage = "Address cannot exceed 250 characters.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Marks is required")]
        [Range(0, 100, ErrorMessage = "Marks must be between 0 to 100.")]
        public float Marks { get; set; }

    }
}
