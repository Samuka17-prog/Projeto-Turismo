namespace ProjetoTurismo_AT.Data
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;
    using ProjetoTurismo_AT.Areas.Identity.Data;
    using ProjetoTurismo_AT.Data;

    public class IdentityDbContextFactory : IDesignTimeDbContextFactory<ProjetoTurismo_ATIdentityDbContext>
    {
        public ProjetoTurismo_ATIdentityDbContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var builder = new DbContextOptionsBuilder<ProjetoTurismo_ATIdentityDbContext>();

            var connectionString = configuration.GetConnectionString("ProjetoTurismo_ATIdentityDbContextConnection");

            builder.UseSqlServer(connectionString);

            return new ProjetoTurismo_ATIdentityDbContext(builder.Options);
        }
    }
}
