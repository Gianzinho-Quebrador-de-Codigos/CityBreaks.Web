using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CityBreaks.Web.Pages
{
    public class FilterPropertiesModel : PageModel
    {
        private readonly ICityService _cityService;
        private readonly IPropertyService _propertyService;

        public FilterPropertiesModel(ICityService cityService, IPropertyService propertyService)
        {
            _cityService = cityService;
            _propertyService = propertyService;
        }

        [BindProperty(SupportsGet = true)]
        [Display(Name = "Diária mínima (R$)")]
        [Range(typeof(decimal), "0", "999999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "A diária mínima deve ser um valor entre zero e R$ 999.999.999,99.")]
        public decimal? MinPrice { get; set; }

        [BindProperty(SupportsGet = true)]
        [Display(Name = "Diária máxima (R$)")]
        [Range(typeof(decimal), "0", "999999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "A diária máxima deve ser um valor entre zero e R$ 999.999.999,99.")]
        public decimal? MaxPrice { get; set; }

        [BindProperty(SupportsGet = true)]
        [Display(Name = "Cidade")]
        public string? CityName { get; set; }

        [BindProperty(SupportsGet = true)]
        [Display(Name = "Nome da propriedade")]
        [StringLength(200, ErrorMessage = "O nome do filtro deve ter até 200 caracteres.")]
        public string? PropertyName { get; set; }

        public List<Property> Properties { get; private set; } = [];
        public SelectList Cities { get; private set; } = null!;

        public async Task OnGetAsync()
        {
            var cities = await _cityService.GetAllAsync();
            Cities = new SelectList(cities, nameof(City.Name), nameof(City.Name), CityName);

            if (MinPrice.HasValue && MaxPrice.HasValue && MinPrice > MaxPrice)
            {
                ModelState.AddModelError(nameof(MaxPrice), "A diária máxima deve ser maior ou igual à diária mínima.");
            }

            if (ModelState.IsValid)
            {
                Properties = await _propertyService.GetFilteredAsync(MinPrice, MaxPrice, CityName ?? string.Empty, PropertyName ?? string.Empty);
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            if (!await _propertyService.DeleteAsync(id))
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Propriedade removida da listagem. O registro foi preservado no histórico.";
            return RedirectToPage(new { MinPrice, MaxPrice, CityName, PropertyName });
        }
    }
}
