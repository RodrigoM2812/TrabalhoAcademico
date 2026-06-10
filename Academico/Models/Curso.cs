using System.ComponentModel.DataAnnotations;

namespace Academico.Models
{
    public class Curso
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        [Display(Name = "Carga Horária")]
        public int CargaHoraria { get; set; }

        [Display(Name = "Departamento")]
        public long? DepartamentoId { get; set; }
        public Departamento? Departamento { get; set; }
    }
}