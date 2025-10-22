using Microsoft.EntityFrameworkCore;
using ContractMonthlyClaimsSystem.Models;

var builder = WebApplication.CreateBuilder(args);

// 1?? Add services to the container.
builder.Services.AddControllersWithViews();

// 2?? Register ApplicationDbContext (update connection string name if needed)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3?? Build the app
var app = builder.Build();

// 4?? Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // for serving CSS, JS, and uploaded files

app.UseRouting();

app.UseAuthorization();

// 5?? Set the default route (controller/action)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=MonthlyClaims}/{action=Submit}/{id?}");

app.Run();