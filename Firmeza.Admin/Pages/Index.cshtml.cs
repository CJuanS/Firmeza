using Firmeza.Application.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Admin.Pages;

public class IndexModel : PageModel
{
    private readonly ProductService _productService;
    private readonly ClientService _clientService;

    public int TotalProducts { get; private set; }
    public int TotalClients { get; private set; }

    public IndexModel(
        ProductService productService,
        ClientService clientService)
    {
        _productService = productService;
        _clientService = clientService;
    }

    public async Task OnGetAsync()
    {
        TotalProducts = (await _productService.GetProductsAsync()).Count;
        TotalClients = (await _clientService.GetClientsAsync()).Count;
    }
}