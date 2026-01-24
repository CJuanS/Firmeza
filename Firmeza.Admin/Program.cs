using Firmeza.Application.Services;
using Firmeza.Infrastructure;
using Firmeza.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Razor Pagesss

builder.Services.AddRazorPages();

// Infrastructure 
builder.Services.AddInfrastructure(builder.Configuration);

// Application Services
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<ClientService>();

// Identity (backend only, UI pausada de momento)
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

var app = builder.Build();

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();

// Identity middleware (aunque no usemos login aún )
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();