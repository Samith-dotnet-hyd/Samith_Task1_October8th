using System.ComponentModel.DataAnnotations;

namespace Samith_Task1_October8th.Models
{
    public class Employee
    {

        [Required(ErrorMessage = "Name is required")]
        public int Id { get; set; }

        [StringLength(30,MinimumLength =3, ErrorMessage = "Name cannot be longer than 30 characters.")]
        public string Name { get; set; }


        public string? Department { get; set; }
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Mobile number must be exactly 10 characters.")]
        public string MobileNo { get; set; }

        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }
    }
}
