using System.ComponentModel.DataAnnotations;

namespace CityBreaks.Web.ViewModels
{
    public class PropertyInputModel
    {
        [Display(Name = "Nome da propriedade")]
        [Required(ErrorMessage = "Informe o nome da propriedade.")]
        [StringLength(200, ErrorMessage = "O nome deve ter até 200 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Diária (R$)")]
        [Range(typeof(decimal), "0.01", "999999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "Informe uma diária maior que zero e de até R$ 999.999.999,99.")]
        public decimal PricePerNight { get; set; }

        [Display(Name = "Cidade")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione uma cidade.")]
        public int CityId { get; set; }
    }
}
