using Firmeza.Client.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;

public class EditModel : PageModel
{
    private readonly ApiClient _api;

    public EditModel(ApiClient api)
    {
        _api = api;
    }

    [BindProperty]
    public Guid Id { get; set; }

    [BindProperty]
    public string Name { get; set; } = "";

    [BindProperty]
    public decimal Price { get; set; }

    [BindProperty]
    public int Stock { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var token = HttpContext.Session.GetString("jwt");
        if (string.IsNullOrEmpty(token))
            return RedirectToPage("/Login");

        _api.SetToken(token);

        var json = await _api.GetAsync($"/api/products/{id}");
        var product = JsonDocument.Parse(json).RootElement;

        Id = product.GetProperty("id").GetGuid();
        Name = product.GetProperty("name").GetString()!;
        Price = product.GetProperty("price").GetDecimal();
        Stock = product.GetProperty("stock").GetInt32();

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
            id = Id,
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

        var response = await _api.PutAsync($"/api/products/{Id}", content);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Login");
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            ModelState.AddModelError("", "No tienes permisos para editar productos");
            return Page();
        }

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Error al actualizar producto");
            return Page();
        }

        return RedirectToPage("/Products/Index");

    }
}