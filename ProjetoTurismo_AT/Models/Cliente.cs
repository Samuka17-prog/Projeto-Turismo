using System.ComponentModel.DataAnnotations;

namespace ProjetoTurismo_AT.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Display(Name = "Nome Completo")]
        [Required(ErrorMessage = "O campo Nome é obrigatório.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "O Nome deve ter no mínimo 5 caracteres.")]
        public string Nome { get; set; }


        [Required(ErrorMessage = "O campo E-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "O endereço de e-mail não é válido.")]
        public string Email { get; set; }

        [Display(Name = "Data de Nascimento")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "O campo Data de Nascimento é obrigatório.")]
        public DateOnly DataNascimento { get; set; }

        public ICollection<Reserva>? Reservas { get; set; }
    }
}
