using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProjetoTurismo_AT.Data;
using ProjetoTurismo_AT.Models;

namespace ProjetoTurismo_AT.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ProjetoTurismoDbContext _context;

        public IndexModel(ProjetoTurismoDbContext context)
        {
            _context = context;
        }

        public IList<Reserva> Reservas { get; set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.Reservas != null)
            {
                Reservas = await _context.Reservas
                    .Include(r => r.Cliente)
                    .Include(r => r.PacoteTuristico)
                    .ToListAsync();
            }
        }
    }
}