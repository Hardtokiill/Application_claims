using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Application_claims.Models
{
    public class Claim
    {
        [Key]
        public int ClaimId { get; set; }

        // who submitted this claim (Identity user id)
        [Required]
        public string SubmittedByUserId { get; set; } = "";

        // copy for display
        public string SubmittedByName { get; set; } = "";

        // Claim details
        [Required]
        public string ClaimType { get; set; } = "";

        public string Description { get; set; } = "";
        [Required]
        public int Month { get; set; }   // 1–12

        [Required]
        public int Year { get; set; }

        [Precision(16, 2)]
        [Range(0.00, 1000000)]
        public decimal HourlyRate { get; set; }

        [Range(0.1, 1000)]
        public decimal HoursWorked { get; set; }

        [Precision(16, 2)]
        public decimal TotalAmount { get; set; }

        public DateTime DateSubmitted { get; set; } = DateTime.UtcNow;

        // workflow
        // Draft, Submitted, Verified, ManagerApproved, HRApproved, Rejected
        public string Status { get; set; } = "Submitted";

        public string? VerifiedByUserId { get; set; }
        public DateTime? VerifiedAt { get; set; }

        public string? ApprovedByUserId { get; set; }
        public DateTime? ApprovedAt { get; set; }

        public string? HRApprovedByUserId { get; set; }
        public DateTime? HRApprovedAt { get; set; }
    }
}
