using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Person
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [EmailAddress]
        [Required(ErrorMessage ="Person Must Need an Email")]
        public string email { get; set; }
        [Range(0, 120)]
        [Required(ErrorMessage ="Please Enter Your Correct Age")]
        public int Age { get; set; }
    }
}
