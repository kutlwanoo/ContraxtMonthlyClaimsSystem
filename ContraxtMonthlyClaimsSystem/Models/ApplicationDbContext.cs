
using Microsoft.EntityFrameworkCore;

namespace ContractMonthlyClaimsSystem.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Lecturer> Lecturers { get; set; }
        public DbSet<MonthlyClaim> MonthlyClaims { get; set; }
        public DbSet<ClaimDocument> ClaimDocuments { get; set; }
    }
}