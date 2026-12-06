using System.ComponentModel.DataAnnotations;

namespace GymSystem.ViewModels
{
    public class EditPlanViewModel
    {

        public string PlanName { get; set; }
        [Required(ErrorMessage = "Description is required ! ")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "DurationDays length between 1 & 200")]
        public string Description { get; set; }

        [Required(ErrorMessage = "DurationDays is required ! ")]
        [Range(1, 365, ErrorMessage = "DurationDays must be between 1 & 365")]
        [Display(Name = "DurationDays (Days)")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price is required ! ")]
        [Range(0.01, 10000, ErrorMessage = "Price must be greater than 0")]
        [Display(Name = "Price (EGP)")]


        public decimal Price { get; set; }

    }
}
