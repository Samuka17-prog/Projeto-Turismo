namespace ProjetoTurismo_AT.Data
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;
    using ProjetoTurismo_AT.Data;

    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ProjetoTurismoDbContext>
    {
        public ProjetoTurismoDbContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var builder = new DbContextOptionsBuilder<ProjetoTurismoDbContext>();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            builder.UseSqlServer(connectionString);

            return new ProjetoTurismoDbContext(builder.Options);
        }
    }
}
