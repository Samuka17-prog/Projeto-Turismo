using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ProjetoTurismo_AT.Areas.Identity.Data;

public class ProjetoTurismo_ATIdentityDbContext : IdentityDbContext<IdentityUser>
{
    public ProjetoTurismo_ATIdentityDbContext(DbContextOptions<ProjetoTurismo_ATIdentityDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
    }
}
