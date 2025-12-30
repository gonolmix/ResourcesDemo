using AutoMapper;
using Company.Resources.Application.IServices;
using Company.Resources.Application.Mappings;
using Company.Resources.Application.Services;
using Company.Resources.Core.Interfaces;
using Company.Resources.Infrastructure.Data;
using Company.Resources.Infrastructure.Repositories;

using Company.Resources.Web.Data;
using Company.Resources.Web.Areas.Identity.Data;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var resourceConnection = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ResourceContext>(options =>
    options.UseSqlServer(resourceConnection));

var identityConnection = builder.Configuration.GetConnectionString("CompanyResourcesWebContextConnection");

builder.Services.AddDbContext<CompanyResourcesWebContext>(options =>
    options.UseSqlServer(identityConnection));

builder.Services
    .AddDefaultIdentity<CompanyResourcesWebUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddRoles<IdentityRole>() 
    .AddEntityFrameworkStores<CompanyResourcesWebContext>();

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IGostRepository, GostRepository>();
builder.Services.AddScoped<IResourceRepository, ResourceRepository>();
builder.Services.AddScoped<IResourceFlowRepository, ResourceFlowRepository>();

builder.Services.AddScoped<IGostService, GostService>();
builder.Services.AddScoped<IResourceService, ResourceService>();
builder.Services.AddScoped<IResourceFlowService, ResourceFlowService>();

builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); 
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    await SeedIdentityData.InitializeAsync(scope.ServiceProvider);
}
app.MapRazorPages();
app.Run();
