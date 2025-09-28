using System.ComponentModel.DataAnnotations;

namespace PrescriptionCost.Models
{
    public class Prescription
    {
        // EF Core will configure the database to generate this value
        public int PrescriptionId { get; set; }

        [Required(ErrorMessage = "Please enter a Medicine.")]
        public string MedicationName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select fill status.")]
        public string FillStatus { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the cost.")]
        [Range(0, 10000, ErrorMessage = "The cost must be a positive number.")]
        public double? Cost { get; set; }

        [Required(ErrorMessage = "Please select request date.")]
        [Display(Name = "Request Date")]
        public DateTime? RequestDate { get; set; } = DateTime.Now;

    }
}
