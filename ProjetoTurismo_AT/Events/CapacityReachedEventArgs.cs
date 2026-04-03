namespace ProjetoTurismo_AT.Events
{
    public class CapacityReachedEventArgs : EventArgs
    {
        public int ClienteId { get; }
        public int QuantidadeViajantes { get; }

        public CapacityReachedEventArgs(int clienteId, int quantidadeViajantes)
        {
            ClienteId = clienteId;
            QuantidadeViajantes = quantidadeViajantes;
        }
    }
}
