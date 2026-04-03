using ProjetoTurismo_AT.Models;

namespace ProjetoTurismo_AT.Services
{
    public class LogService
    {
        public static void LogInfoCliente(Reserva r) => System.Diagnostics.Debug.WriteLine($"[LOG-CLIENTE] Reserva para Cliente ID: {r.ClienteId}");
        public static void LogInfoPacote(Reserva r) => System.Diagnostics.Debug.WriteLine($"[LOG-PACOTE] Reserva para Pacote ID: {r.PacoteTuristicoId}");
        public static void LogInfoValor(Reserva r) => System.Diagnostics.Debug.WriteLine($"[LOG-VALOR] Reserva com valor total: {r.ValorTotal:C}");
    }
}
