using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjetoTurismo_AT.Data;
using ProjetoTurismo_AT.Models;

namespace ProjetoTurismo_AT.Pages.PacotesTuristicos
{
    public class CreateModel : PageModel
    {
        private readonly ProjetoTurismo_AT.Data.ProjetoTurismoDbContext _context;

        public CreateModel(ProjetoTurismo_AT.Data.ProjetoTurismoDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
        ViewData["DestinoId"] = new SelectList(_context.Destinos, "Id", "Nome");
            return Page();
        }

        [BindProperty]
        public PacoteTuristico PacoteTuristico { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.PacotesTuristicos.Add(PacoteTuristico);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
