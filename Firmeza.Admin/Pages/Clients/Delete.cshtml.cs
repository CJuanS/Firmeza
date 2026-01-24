using Firmeza.Application.Services;
using Firmeza.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Admin.Pages.Clients;

public class DeleteModel : PageModel
{
    private readonly ClientService _clientService;

    public DeleteModel(ClientService clientService)
    {
        _clientService = clientService;
    }

    [BindProperty]
    public Client Client { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        Client = await _clientService.GetClientByIdAsync(id)
                 ?? throw new Exception("Cliente no encontrado");

        if (Client == null)
        {
            return NotFound();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        await _clientService.DeleteClientAsync(id);
        TempData["Success"] = "Operación realizada correctamente";
        return RedirectToPage("Index");

    }
}