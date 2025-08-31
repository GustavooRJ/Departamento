using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Departamento.Models
{
    public class DepartamentoModel
    {
        public int DepartamentoID { get; set; }

        [DisplayName("Nome do Departamento")]
        [Required(ErrorMessage = "O nome do departamento é obrigatório")]
        public string Nome { get; set; }

        [DisplayName("Responsável")]
        [Required(ErrorMessage = "O responsável é obrigatório")]
        public string Responsavel { get; set; }

        [DisplayName("Ramal")]
        [Required(ErrorMessage = "O ramal é obrigatório")]
        public string Ramal { get; set; }
    }
}
