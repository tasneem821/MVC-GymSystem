using System.ComponentModel.DataAnnotations;

namespace MVC_GymSystem.ViewModels.Plans
{
    public class UpdateViewModel
    {
        [Display(Name = "Plan")]
        public string PlanName { get; set; } = default!;

        [Required(ErrorMessage ="Description Is Required")]
        [StringLength(200,MinimumLength =5,ErrorMessage ="Description Must be between 5 to 200 chars")]
        public string Description { get; set; } = default!;


        [Required(ErrorMessage = "Duration Is Required")]
        [Display(Name = "Duration(Days)")]
        [Range(1, 365, ErrorMessage = "Duration Must be between 1 to 365 days")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price Is Required")]
        [Display(Name = "Price(EGP)")]
        [Range(0.01, 10000, ErrorMessage = "Price Must Be Greater than 0")]
        public decimal Price { get; set; }


    }
}
