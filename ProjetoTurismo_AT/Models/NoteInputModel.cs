   using System.ComponentModel.DataAnnotations;

    namespace ProjetoTurismo_AT.Models
    {
        public class NoteInputModel
        {
            [Required(ErrorMessage = "O nome do arquivo é obrigatório.")]
            [RegularExpression(@"^[a-zA-Z0-9_\-]+$", ErrorMessage = "O nome do arquivo deve conter apenas letras, números, _ ou -.")]
            public string FileName { get; set; }

            [Required(ErrorMessage = "O conteúdo da anotação é obrigatório.")]
            [MinLength(1, ErrorMessage = "O conteúdo não pode estar vazio.")]
            public string Content { get; set; }
        }
    }
