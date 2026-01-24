using Firmeza.Client.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;

public class RegisterModel : PageModel
{
    private readonly ApiClient _api;

    public RegisterModel(ApiClient api)
    {
        _api = api;
    }

    [BindProperty]
    public string Email { get; set; } = "";

    [BindProperty]
    public string Password { get; set; } = "";

    [BindProperty]
    public string ConfirmPassword { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        if (Password != ConfirmPassword)
        {
            ModelState.AddModelError("", "Las contraseñas no coinciden");
            return Page();
        }

        var payload = new
        {
            email = Email,
            password = Password
        };

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _api.PostAsync("/api/Auth/register", content);

        if (!response.IsSuccessStatusCode)
        {
            json = await response.Content.ReadAsStringAsync();

            try
            {
                var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("errors", out var errors))
                {
                    foreach (var err in errors.EnumerateArray())
                    {
                        ModelState.AddModelError("", err.GetString()!);
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Error al registrar el usuario.");
                }
            }
            catch
            {
                ModelState.AddModelError("", "Error al registrar el usuario.");
            }

            return Page();

        }

        TempData["Success"] = "Usuario registrado correctamente. Ya puedes iniciar sesión.";
        return RedirectToPage("/Login");
    }
}