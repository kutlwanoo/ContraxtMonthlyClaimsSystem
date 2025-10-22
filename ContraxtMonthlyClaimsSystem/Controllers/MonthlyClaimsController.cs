using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContractMonthlyClaimsSystem.Models;

namespace ContractMonthlyClaimsSystem.Controllers
{
    public class MonthlyClaimsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MonthlyClaimsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Submit Claim Form
        [HttpGet]
        public IActionResult Submit() => View();

        // POST: Submit Claim
        [HttpPost]
        public async Task<IActionResult> Submit(MonthlyClaim claim, IFormFile? document)
        {
            if (!ModelState.IsValid) return View(claim);

            _context.MonthlyClaims.Add(claim);
            await _context.SaveChangesAsync();

            // Handle file upload
            if (document != null && document.Length > 0)
            {
                var uploadDir = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadDir);
                var filePath = Path.Combine(uploadDir, document.FileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await document.CopyToAsync(stream);
                }

                var claimDoc = new ClaimDocument
                {
                    MonthlyClaimId = claim.MonthlyClaimId,
                    FileName = document.FileName,
                    FilePath = "/uploads/" + document.FileName,
                    ContentType = document.ContentType
                };

                _context.ClaimDocuments.Add(claimDoc);
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Claim submitted successfully!";
            return RedirectToAction("Submit");
        }

        // GET: Review Claims (Coordinator/Manager)
        [HttpGet]
        public async Task<IActionResult> Review()
        {
            var claims = await _context.MonthlyClaims
                .Include(c => c.Lecturer)
                .Include(c => c.Documents)
                .ToListAsync();

            return View(claims);
        }

        // POST: Approve/Reject Claim
        [HttpPost]
        public async Task<IActionResult> ChangeStatus(int id, ClaimStatus status)
        {
            var claim = await _context.MonthlyClaims.FindAsync(id);
            if (claim == null) return NotFound();

            claim.Status = status;
            await _context.SaveChangesAsync();

            return RedirectToAction("Review");
        }
    }
}