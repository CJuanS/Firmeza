using Firmeza.Client.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

public class ProductsModel : PageModel
{
    private readonly ApiClient _api;
    public List<JsonElement> Products { get; set; } = new();

    public ProductsModel(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var token = HttpContext.Session.GetString("jwt");

        if (string.IsNullOrEmpty(token))
        {
            return RedirectToPage("/Login");
        }

        _api.SetToken(token);

        var json = await _api.GetAsync("/api/products");
        Products = JsonDocument.Parse(json)
            .RootElement
            .EnumerateArray()
            .ToList();

        return Page();
    }

}