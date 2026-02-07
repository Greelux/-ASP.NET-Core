using Microsoft.AspNetCore.Mvc.RazorPages;

public class RestaurantModel : PageModel
{
    public string Name { get; private set; } = "Sunset Bistro";
    public string Address { get; private set; } = "Київ, вул. Прикладна 10";
    public string Phone { get; private set; } = "+380 (00) 000-00-00";
    public string Hours { get; private set; } = "10:00 – 22:00";
    public string Description { get; private set; } =
        "Затишний ресторан з європейською кухнею та авторськими десертами.";

    public void OnGet() { }
}
