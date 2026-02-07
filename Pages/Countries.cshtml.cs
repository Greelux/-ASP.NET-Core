using Microsoft.AspNetCore.Mvc.RazorPages;

public record Country(string Name, string Capital, string Continent);

public class CountriesModel : PageModel
{
    public List<Country> Countries { get; private set; } = new();

    public void OnGet()
    {
        Countries = new()
        {
            new("Україна", "Київ", "Європа"),
            new("Польща", "Варшава", "Європа"),
            new("Японія", "Токіо", "Азія"),
            new("Канада", "Оттава", "Північна Америка"),
            new("Австралія", "Канберра", "Австралія")
        };
    }
}
