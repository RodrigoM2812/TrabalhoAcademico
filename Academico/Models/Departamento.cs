using System.ComponentModel.DataAnnotations;

namespace Academico.Models
{
    public class Departamento
    {
        public long Id { get; set; }
        public string Nome { get; set; }

        [Display(Name = "Instituição")]
        public int? InstituicaoID { get; set; }
        public Instituicao? Instituicao { get; set; }
        public virtual ICollection<Curso>? Cursos { get; set; }
    }
}
