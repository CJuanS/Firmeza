using Firmeza.Application.Services;
using Firmeza.Domain.Entities;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Admin.Pages.Clients;

public class IndexModel : PageModel
{
    private readonly ClientService _clientService;

    public IndexModel(ClientService clientService)
    {
        _clientService = clientService;
    }

    public List<Client> Clients { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Clients = await _clientService.GetClientsAsync();
    }
}