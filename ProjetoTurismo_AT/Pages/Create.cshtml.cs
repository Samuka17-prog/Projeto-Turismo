using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjetoTurismo_AT.Data;
using ProjetoTurismo_AT.Delegates;
using ProjetoTurismo_AT.Events;
using ProjetoTurismo_AT.Models;
using ProjetoTurismo_AT.Services;

namespace ProjetoTurismo_AT.Pages
{
    public class CreateModel : PageModel
    {
        private readonly ProjetoTurismoDbContext _context;
        public event EventHandler<CapacityReachedEventArgs> CapacityReached;

        [BindProperty]
        public Reserva Reserva { get; set; }

        public CreateModel(ProjetoTurismoDbContext context)
        {
            _context = context;
            this.CapacityReached += HandleCapacityReached;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nome");
            ViewData["PacoteTuristicoId"] = new SelectList(
                await _context.PacotesTuristicos.Where(p => !p.IsDeleted && p.DataInicio > DateTime.Now).ToListAsync(),
                "Id", "Titulo");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync();
                return Page();
            }

            var cliente = await _context.Clientes.FindAsync(Reserva.ClienteId);
            var pacote = await _context.PacotesTuristicos.FindAsync(Reserva.PacoteTuristicoId);

            if (cliente == null || pacote == null)
            {
                ModelState.AddModelError(string.Empty, "Cliente ou Pacote Turístico inválido.");
                await OnGetAsync();
                return Page();
            }

            CalculateDiscountDelegate discountCalculator = DescontoService.AplicarDescontoIdoso;
            decimal precoComDesconto = discountCalculator(cliente.DataNascimento, pacote.Preco);

            Func<int, decimal, decimal> calcularValorTotal = (qtd, preco) => qtd * preco;
            Reserva.ValorTotal = calcularValorTotal(Reserva.QuantidadeViajantes, precoComDesconto);
            Reserva.DataReserva = DateTime.Now;

            if (Reserva.QuantidadeViajantes > 10)
            {
                CapacityReached?.Invoke(this, new CapacityReachedEventArgs(Reserva.ClienteId, Reserva.QuantidadeViajantes));
            }

            Action<Reserva> logAction = LogService.LogInfoCliente;
            logAction += LogService.LogInfoPacote;
            logAction += LogService.LogInfoValor;
            logAction(Reserva);

            _context.Reservas.Add(Reserva);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private void HandleCapacityReached(object? sender, CapacityReachedEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"[ALERTA-EVENTO] A reserva para o Cliente ID {e.ClienteId} ultrapassou 10 viajantes ({e.QuantidadeViajantes}). Oferecer ao cliente um serviço de transfer.");
        }
    }
}
