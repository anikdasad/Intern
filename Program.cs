using Microsoft.EntityFrameworkCore;
using StackOverflowClone.Data;
using StackOverflowClone.Services;
using StackOverflowClone.Models; // If AppDbContext is in Models namespace

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<Bash.Data.AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<QAService>();

builder.Services.AddControllersWithViews();  

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();