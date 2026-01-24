using Firmeza.Application.Services;
using Firmeza.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Admin.Pages.Clients;

public class CreateModel : PageModel
{
    private readonly ClientService _clientService;

    public CreateModel(ClientService clientService)
    {
        _clientService = clientService;
    }

    [BindProperty]
    public Client Client { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _clientService.CreateClientAsync(Client);
        TempData["Success"] = "Operación realizada correctamente";
        return RedirectToPage("Index");

    }
}