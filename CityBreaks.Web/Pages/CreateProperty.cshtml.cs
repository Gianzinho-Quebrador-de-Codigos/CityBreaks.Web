using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using CityBreaks.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Pages
{
    public class CreatePropertyModel : PageModel
    {
        private readonly CityBreaksContext _context;

        public CreatePropertyModel(CityBreaksContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PropertyInputModel Input { get; set; } = new();

        public SelectList Cities { get; private set; } = null!;

        public async Task OnGetAsync(int? cityId)
        {
            if (cityId.HasValue)
            {
                Input.CityId = cityId.Value;
            }

            await LoadCitiesAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var city = await _context.Cities.AsNoTracking()
                .FirstOrDefaultAsync(city => city.Id == Input.CityId);

            if (city is null)
            {
                ModelState.AddModelError($"{nameof(Input)}.{nameof(Input.CityId)}", "Selecione uma cidade existente.");
            }

            if (!ModelState.IsValid)
            {
                await LoadCitiesAsync();
                return Page();
            }

            var property = new Property
            {
                Name = Input.Name.Trim(),
                PricePerNight = Input.PricePerNight,
                CityId = Input.CityId
            };

            await _context.Properties.AddAsync(property);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Propriedade cadastrada com sucesso.";
            return RedirectToPage("/CityDetails", new { name = city!.Name });
        }

        private async Task LoadCitiesAsync()
        {
            var cities = await _context.Cities.AsNoTracking()
                .OrderBy(city => city.Name)
                .Select(city => new { city.Id, Label = city.Name + " — " + city.Country.CountryName })
                .ToListAsync();

            Cities = new SelectList(cities, "Id", "Label", Input.CityId);
        }
    }
}
