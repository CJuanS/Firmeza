using Firmeza.Application.Services;
using Firmeza.Domain.Entities;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Admin.Pages.Products;

public class IndexModel : PageModel
{
    private readonly ProductService _productService;

    public IndexModel(ProductService productService)
    {
        _productService = productService;
    }

    public List<Product> Products { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Products = await _productService.GetProductsAsync();
    }
}