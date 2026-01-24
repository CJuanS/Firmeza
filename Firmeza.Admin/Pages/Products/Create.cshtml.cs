using Firmeza.Application.Services;
using Firmeza.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Admin.Pages.Products;

public class CreateModel : PageModel
{
    private readonly ProductService _productService;

    public CreateModel(ProductService productService)
    {
        _productService = productService;
    }

    [BindProperty]
    public Product Product { get; set; } = new();

    public void OnGet()
    {
    }
    
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            if (Product.Price < 0)
            {
                ModelState.AddModelError("Product.Price", "El precio no puede ser negativo");
            }

            if (Product.Stock < 0)
            {
                ModelState.AddModelError("Product.Stock", "El stock no puede ser negativo");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

        }

        await _productService.CreateProductAsync(Product);
        TempData["Success"] = "Operación realizada correctamente";
        return RedirectToPage("Index");

    }
}