namespace ContractMonthlyClaimsSystem.Models
{
    public class Lecturer
    {
        public int LecturerId { get; set; }
        public string FullName { get; set; }
        public string Department { get; set; }
        public ICollection<MonthlyClaim>? MonthlyClaims { get; set; }
    }
}