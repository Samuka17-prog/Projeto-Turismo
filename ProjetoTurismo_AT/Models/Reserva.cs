using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetoTurismo_AT.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "É obrigatório selecionar um Cliente.")]
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        [Required(ErrorMessage = "É obrigatório selecionar um Pacote Turístico.")]
        public int PacoteTuristicoId { get; set; }
        public PacoteTuristico? PacoteTuristico { get; set; }

        [Required(ErrorMessage = "O campo Quantidade de Viajantes é obrigatório.")]
        [Range(1, int.MaxValue, ErrorMessage = "A quantidade de viajantes deve ser no mínimo 1.")]
        public int QuantidadeViajantes { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal ValorTotal { get; set; } 

        public DateTime DataReserva { get; set; } 
    }
}
