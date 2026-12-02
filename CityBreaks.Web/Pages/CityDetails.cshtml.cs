using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityBreaks.Web.Pages
{
    public class CityDetailsModel : PageModel
    {
        private readonly ICityService _cityService;
        private readonly IPropertyService _propertyService;

        public CityDetailsModel(ICityService cityService, IPropertyService propertyService)
        {
            _cityService = cityService;
            _propertyService = propertyService;
        }

        public City City { get; private set; } = null!;

        public async Task<IActionResult> OnGetAsync([FromRoute] string name)
        {
            var city = await _cityService.GetByNameAsync(name);

            if (city is null)
            {
                return NotFound();
            }

            City = city;
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync([FromRoute] string name, int id)
        {
            var city = await _cityService.GetByNameAsync(name);

            if (city is null || !city.Properties.Any(property => property.Id == id))
            {
                return NotFound();
            }

            if (!await _propertyService.DeleteAsync(id))
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Propriedade removida da listagem. O registro foi preservado no histórico.";
            return RedirectToPage(new { name = city.Name });
        }
    }
}
