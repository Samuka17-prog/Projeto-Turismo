using ProjetoTurismo_AT.Models;
using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;

namespace ProjetoTurismo_AT.Data
{
    public class ProjetoTurismoDbContext : DbContext
    {
        public ProjetoTurismoDbContext(DbContextOptions<ProjetoTurismoDbContext> options)
       : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Destino> Destinos { get; set; }
        public DbSet<PacoteTuristico> PacotesTuristicos { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
