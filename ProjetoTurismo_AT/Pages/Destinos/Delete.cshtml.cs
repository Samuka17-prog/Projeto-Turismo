using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProjetoTurismo_AT.Data;
using ProjetoTurismo_AT.Models;

namespace ProjetoTurismo_AT.Pages.Destinos
{
    public class DeleteModel : PageModel
    {
        private readonly ProjetoTurismo_AT.Data.ProjetoTurismoDbContext _context;

        public DeleteModel(ProjetoTurismo_AT.Data.ProjetoTurismoDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Destino Destino { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var destino = await _context.Destinos.FirstOrDefaultAsync(m => m.Id == id);

            if (destino is not null)
            {
                Destino = destino;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var destino = await _context.Destinos.FindAsync(id);
            if (destino != null)
            {
                Destino = destino;
                _context.Destinos.Remove(Destino);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
