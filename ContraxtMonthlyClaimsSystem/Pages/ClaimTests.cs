using ContractMonthlyClaimsSystem.Models;
using Xunit;

public class ClaimTests
{
    [Fact]
    public void TotalAmount_ShouldCalculateCorrectly()
    {
        var claim = new MonthlyClaim { HoursWorked = 10, HourlyRate = 150 };
        Assert.Equal(1500, claim.TotalAmount);
    }
}
