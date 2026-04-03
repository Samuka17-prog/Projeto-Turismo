using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjetoTurismo_AT.Data;
using ProjetoTurismo_AT.Models;

namespace ProjetoTurismo_AT.Pages.Clientes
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
            return Page();
        }

        [BindProperty]
        public Cliente Cliente { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Clientes.Add(Cliente);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
