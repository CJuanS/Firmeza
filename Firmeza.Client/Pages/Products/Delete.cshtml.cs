using Firmeza.Client.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

public class DeleteModel : PageModel
{
    private readonly ApiClient _api;

    public DeleteModel(ApiClient api)
    {
        _api = api;
    }

    [BindProperty]
    public Guid Id { get; set; }

    [BindProperty]
    public string Name { get; set; } = "";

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

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var token = HttpContext.Session.GetString("jwt");
        if (string.IsNullOrEmpty(token))
            return RedirectToPage("/Login");

        _api.SetToken(token);

        var response = await _api.DeleteAsync($"/api/products/{Id}");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Login");
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            ModelState.AddModelError("", "No tienes permisos para eliminar productos");
            return Page();
        }

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Error al eliminar producto");
            return Page();
        }


        return RedirectToPage("/Products/Index");

    }
}