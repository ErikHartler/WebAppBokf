using BlazorApp2.Data;
using EFData;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme)
   .AddNegotiate();

builder.Services.AddAuthorization(options =>
{
    // By default, all incoming requests will be authorized according to the default policy.
    options.FallbackPolicy = options.DefaultPolicy;
});

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddControllersWithViews()
    .AddApplicationPart(typeof(WebAppCRUD.Controllers.HomeController).Assembly);

string connectionString = builder.Configuration.GetConnectionString("Bokf")
    ?? throw new InvalidOperationException("Connection string 'Bokf' is not configured.");
builder.Services.AddDbContext<BokforingContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapBlazorHub();
app.MapControllerRoute(
    name: "webappcrud",
    pattern: "mvc/{controller=Home}/{action=Index}/{id?}");
app.MapFallbackToPage("/_Host");

app.Run();
