using ContractMonthlyClaimsSystem.Models;

namespace ContractMonthlyClaimsSystem.Models
{
    public enum ClaimStatus { Pending, Verified, Approved, Rejected, Settled }

    public class MonthlyClaim
    {

        public int MonthlyClaimId { get; set; }
        public int LecturerId { get; set; }
        public Lecturer Lecturer { get; set; }
        public DateTime SubmissionDate { get; set; } = DateTime.Now;
        public decimal HoursWorked { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal TotalAmount => HoursWorked * HourlyRate;
        public string? Notes { get; set; }
        public ClaimStatus Status { get; set; } = ClaimStatus.Pending;
        public ICollection<ClaimDocument>? Documents { get; set; }
    }
}