namespace ProjetoTurismo_AT.Services
{
    public class DescontoService
    {
        public static decimal AplicarDescontoIdoso(DateOnly dataNascimentoCliente, decimal precoOriginal)
        {
            var hoje = DateOnly.FromDateTime(DateTime.Today);
            int idade = hoje.Year - dataNascimentoCliente.Year;
            if (dataNascimentoCliente > hoje.AddYears(-idade)) idade--;

            if (idade > 65)
            {
                System.Diagnostics.Debug.WriteLine($"[DESCONTO] Aplicado desconto de 10% para cliente com idade {idade}.");
                return precoOriginal * 0.90m;
            }
            return precoOriginal;
        }
    }
}
