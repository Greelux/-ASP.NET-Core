using Microsoft.AspNetCore.Mvc.RazorPages;

public record Restaurant(string Name, string City, string Cuisine);

public class RandomModel : PageModel
{
    public char Letter { get; private set; }

    public List<Restaurant> Restaurants { get; private set; } = new();

    public void OnGet()
    {
        Letter = (char)('A' + Random.Shared.Next(26));

        Restaurants = new()
        {
            new("Sunset Bistro", "Київ", "Європейська"),
            new("Sushi Wave", "Львів", "Японська"),
            new("Pasta Point", "Одеса", "Італійська"),
            new("BBQ House", "Харків", "Американська")
        };
    }
}
