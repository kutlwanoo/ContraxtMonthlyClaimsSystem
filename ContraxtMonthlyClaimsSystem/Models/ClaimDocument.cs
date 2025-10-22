namespace ContractMonthlyClaimsSystem.Models
{
    public class ClaimDocument
    {
        public int DocumentId { get; set; }
        public int MonthlyClaimId { get; set; }
        public MonthlyClaim MonthlyClaim { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string ContentType { get; set; }
    }
}