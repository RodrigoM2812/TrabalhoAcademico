using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.Models
{
    public class Aluno
    {
        public int AlunoID { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [DisplayName("Nome do Aluno")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O Email é obrigatório.")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "O e-mail deve ser válido")]
        [DisplayName("E-mail")]
        public string Email { get; set; }

        [DisplayName("Telefone")]
        public string? Telefone { get; set; }

        [DisplayName("Endereço")]
        public string? Endereco { get; set; }

        [DisplayName("Complemento")]
        public string? Complemento { get; set; }

        [DisplayName("Município")]
        public string? Municipio { get; set; }
        [DisplayName("Bairro")]
        public string? Bairro { get; set; }

        [DisplayName("UF")]
        public string? UF { get; set; }

        [Required(ErrorMessage = "O CEP é obrigatório.")]
        [RegularExpression(@"^\d{5}-\d{3}$", ErrorMessage = "O cep deve estar no formato xxxxx-xxx")]
        [DisplayName("CEP")]
        public string Cep { get; set; }
    }
}