using Firmeza.Application.Services;
using Firmeza.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Admin.Pages.Products;

public class DeleteModel : PageModel
{
    private readonly ProductService _productService;

    public DeleteModel(ProductService productService)
    {
        _productService = productService;
    }

    [BindProperty]
    public Product Product { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        Product = await _productService.GetProductByIdAsync(id)
                  ?? throw new Exception("Producto no encontrado");
        
        if (Product == null)
        {
            return NotFound();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        await _productService.DeleteProductAsync(id);
        TempData["Success"] = "Operación realizada correctamente";
        return RedirectToPage("Index");

    }
}