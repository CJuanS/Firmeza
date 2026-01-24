using Firmeza.Client.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;

public class LoginModel : PageModel
{
    private readonly ApiClient _api;

    public LoginModel(ApiClient api)
    {
        _api = api;
    }

    [BindProperty]
    public string Email { get; set; } = "";

    [BindProperty]
    public string Password { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        var json = JsonSerializer.Serialize(new
        {
            email = Email,
            password = Password
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _api.PostAsync("/api/auth/login", content);

        if (!response.IsSuccessStatusCode)
            return Page();

        var result = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var token = result.RootElement.GetProperty("token").GetString()!;

        HttpContext.Session.SetString("jwt", token);
        return RedirectToPage("/Products/Index");

    }
}