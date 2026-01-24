using Firmeza.Application.Services;
using Firmeza.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Admin.Pages.Products;

public class EditModel : PageModel
{
    private readonly ProductService _productService;

    public EditModel(ProductService productService)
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

        await _productService.UpdateProductAsync(Product);
        TempData["Success"] = "Operación realizada correctamente";
        return RedirectToPage("Index");

    }

}