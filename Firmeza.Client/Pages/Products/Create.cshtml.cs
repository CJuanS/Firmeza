using Firmeza.Client.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;

public class CreateModel : PageModel
{
    private readonly ApiClient _api;

    public CreateModel(ApiClient api)
    {
        _api = api;
    }

    [BindProperty]
    public string Name { get; set; } = "";

    [BindProperty]
    public decimal Price { get; set; }

    [BindProperty]
    public int Stock { get; set; }

    public IActionResult OnGet()
    {
        var token = HttpContext.Session.GetString("jwt");
        if (string.IsNullOrEmpty(token))
            return RedirectToPage("/Login");

        return Page();
        
    }

    public async Task<IActionResult> OnPostAsync()
    {
        
        var token = HttpContext.Session.GetString("jwt");
        if (string.IsNullOrEmpty(token))
            return RedirectToPage("/Login");

        _api.SetToken(token);

        var json = JsonSerializer.Serialize(new
        {
            name = Name,
            price = Price,
            stock = Stock
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");
            
        if (Price < 0)
        {
            ModelState.AddModelError(nameof(Price), "El precio no puede ser negativo");
        }

        if (Stock < 0)
        {
            ModelState.AddModelError(nameof(Stock), "El stock no puede ser negativo");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }
        
        var response = await _api.PostAsync("/api/products", content);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Login");
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            ModelState.AddModelError("", "No tienes permisos para crear productos");
            return Page();
        }

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Error al crear producto");
            return Page();
        }

        return RedirectToPage("/Products/Index");

    }
}