using Company.Resources.Web.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Company.Resources.Web.Data;

public class CompanyResourcesWebContext : IdentityDbContext<CompanyResourcesWebUser>
{
    public CompanyResourcesWebContext(DbContextOptions<CompanyResourcesWebContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }
}
