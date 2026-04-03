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
    public class DeleteModel : PageModel
    {
        private readonly ProjetoTurismo_AT.Data.ProjetoTurismoDbContext _context;

        public DeleteModel(ProjetoTurismo_AT.Data.ProjetoTurismoDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PacoteTuristico PacoteTuristico { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacoteturistico = await _context.PacotesTuristicos.FirstOrDefaultAsync(m => m.Id == id);

            if (pacoteturistico is not null)
            {
                PacoteTuristico = pacoteturistico;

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

            var pacoteturistico = await _context.PacotesTuristicos.FindAsync(id);
            if (pacoteturistico != null)
            {
                PacoteTuristico = pacoteturistico;
                pacoteturistico.IsDeleted = true;
                _context.Attach(pacoteturistico).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
