using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetoTurismo_AT.Models
{
    public class PacoteTuristico
    {
        public int Id { get; set; }

        [Display(Name = "Título do Pacote")]
        [Required(ErrorMessage = "O campo Título é obrigatório.")]
        [StringLength(150, MinimumLength = 5, ErrorMessage = "O Título deve ter no mínimo 5 caracteres.")]
        public string Titulo { get; set; }

        [Display(Name = "Data de Partida")]
        [Required(ErrorMessage = "O campo Data de Início é obrigatório.")]
        public DateTime DataInicio { get; set; }

        [Required(ErrorMessage = "O campo Preço é obrigatório.")]
        [Column(TypeName = "decimal(18, 2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O Preço do pacote deve ser maior que zero.")]
        public decimal Preco { get; set; }

        [Required(ErrorMessage = "É obrigatório selecionar um Destino.")]
        public int DestinoId { get; set; }
        public Destino? Destino { get; set; }

        [Display(Name = "Inativo?")]
        public bool IsDeleted { get; set; } = false;
    }
}
