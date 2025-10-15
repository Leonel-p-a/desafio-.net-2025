using System.ComponentModel.DataAnnotations;

namespace Cadastro.ViewModels
{
    public class ProductViewModel
    {
        [Key]
        [Display(Name = "Código")]
        public int Id { get; set; }

        [Display(Name = "Nome do Produto")]
        [Required(ErrorMessage = "O nome do produto é requerido.")]
        public string Name { get; set; }

        [Display(Name = "Valor")]
        [Required(ErrorMessage = "O valor é requerido.")]
        public decimal Value { get; set; }

        [Display(Name = "Cliente")]
        [Required(ErrorMessage = "Selecione um cliente.")]
        public int ClientId { get; set; }

        [Display(Name = "Nome do Cliente")]
        public string ClientName { get; set; }

        [Display(Name = "Disponível")]
        public bool Available { get; set; }
    }
}