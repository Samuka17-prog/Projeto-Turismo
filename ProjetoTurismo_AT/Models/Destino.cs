using System.ComponentModel.DataAnnotations;

namespace ProjetoTurismo_AT.Models
{
    public class Destino
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O campo Nome é obrigatório.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "O Nome do destino deve ter no mínimo 5 caracteres.")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O campo País é obrigatório.")]
        public string Pais { get; set; }
        public ICollection<PacoteTuristico>? PacotesTuristicos { get; set; }
    }
}
