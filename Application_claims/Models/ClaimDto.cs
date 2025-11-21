using System.ComponentModel.DataAnnotations;

namespace Application_claims.Models
{
    public class ClaimDto
    {
        [Required]
        [Display(Name = "Claim Type")]
        public string ClaimType { get; set; } = "";

        [Display(Name = "Description")]
        public string Description { get; set; } = "";

        [Required]
        [Range(0.01, 100000)]
        [Display(Name = "Hourly Rate (R)")]
        public decimal HourlyRate { get; set; }

        [Required]
        [Range(0.1, 1000)]
        [Display(Name = "Hours Worked")]
        public decimal HoursWorked { get; set; }
    }
}
