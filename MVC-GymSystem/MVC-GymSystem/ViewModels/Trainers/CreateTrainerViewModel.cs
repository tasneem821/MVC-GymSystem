using MVC_GymSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace MVC_GymSystem.ViewModels.Trainers
{
    public class CreateTrainerViewModel
    {
        [Required(ErrorMessage = "The Name is Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The Name need to be between 2 to 50")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name contain only letters and spaces")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "The Email is Required")]
        [StringLength(100, ErrorMessage = "The email cannot increase more than 100 charcter")]
        [EmailAddress(ErrorMessage = "Invalid Email Format")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "The Phone Number is Required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone Number Need to be vaild Egyption Number")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "The Date Of Birth is Required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date Of Birth")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "The Gender is Required")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Gender Is required")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "The Specialties is Required")]
        [EnumDataType(typeof(Specialties), ErrorMessage = "Specialties Is required")]
        [Display(Name = "Specialty")]
        public Specialties Specialties { get; set; }

        [Required(ErrorMessage = "The Building Number is Required")]
        [Range(1, 9000, ErrorMessage = "Building Number need to be between 1 to 9000")]
        [Display(Name = "Building No.")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "The City is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "The City Name need to be between 2 to 100")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City contain only letters and spaces")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage = "The Street is Required")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "The Street Name need to be between 2 to 150")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street contain only letters, spaces, digits")]
        public string Street { get; set; } = default!;
    }
}
