using CityBreaks.Web.Data;
using CityBreaks.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Pages
{
    public class EditPropertyModel : PageModel
    {
        private readonly CityBreaksContext _context;

        public EditPropertyModel(CityBreaksContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PropertyInputModel Input { get; set; } = new();

        public int PropertyId { get; private set; }
        public SelectList Cities { get; private set; } = null!;

        public async Task<IActionResult> OnGetAsync([FromRoute] int id)
        {
            var property = await _context.Properties.FindAsync(id);

            if (property is null || property.DeletedAt.HasValue)
            {
                return NotFound();
            }

            PropertyId = property.Id;
            Input = new PropertyInputModel
            {
                Name = property.Name,
                PricePerNight = property.PricePerNight,
                CityId = property.CityId
            };

            await LoadCitiesAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync([FromRoute] int id)
        {
            var property = await _context.Properties.FindAsync(id);

            if (property is null || property.DeletedAt.HasValue)
            {
                return NotFound();
            }

            PropertyId = property.Id;

            if (!await _context.Cities.AnyAsync(city => city.Id == Input.CityId))
            {
                ModelState.AddModelError($"{nameof(Input)}.{nameof(Input.CityId)}", "Selecione uma cidade existente.");
            }

            if (ModelState.IsValid && await TryUpdateModelAsync(property, nameof(Input),
                    editable => editable.Name,
                    editable => editable.PricePerNight,
                    editable => editable.CityId))
            {
                property.Name = property.Name.Trim();
                await _context.SaveChangesAsync();

                var cityName = await _context.Cities.Where(city => city.Id == property.CityId)
                    .Select(city => city.Name).SingleAsync();

                TempData["SuccessMessage"] = "Propriedade atualizada com sucesso.";
                return RedirectToPage("/CityDetails", new { name = cityName });
            }

            await LoadCitiesAsync();
            return Page();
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
