using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProjetoTurismo_AT.Data;
using ProjetoTurismo_AT.Models;

namespace ProjetoTurismo_AT.Pages.PacotesTuristicos
{
    public class IndexModel : PageModel
    {
        private readonly ProjetoTurismo_AT.Data.ProjetoTurismoDbContext _context;

        public IndexModel(ProjetoTurismo_AT.Data.ProjetoTurismoDbContext context)
        {
            _context = context;
        }

        public IList<PacoteTuristico> PacoteTuristico { get;set; } = default!;

        public async Task OnGetAsync()
        {
            PacoteTuristico = await _context.PacotesTuristicos
                 .Where(p => !p.IsDeleted)
                .Include(p => p.Destino).ToListAsync();
        }
    }
}
