using System.ComponentModel.DataAnnotations;

namespace GymManagement.BLL.ViewModels.Members
{
    public class HealthRecordViewModel
    {
        [Range(0.1, 300, ErrorMessage = "Height must be greater than 0")]
        public decimal Height { get; set; }
        [Range(0.1, 500, ErrorMessage = "Weight must be greater than 0")]
        public decimal Weight { get; set; }
        [Required(ErrorMessage = "Blood Type is required")]
        [StringLength(3, ErrorMessage = "Blood Type must be 3 charecters or less ")]
        public string BloodType { get; set; } = default!;
        public string? Note { get; set; } = default!;

    }
}
