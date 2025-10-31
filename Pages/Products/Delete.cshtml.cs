using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HomeWork1.Helpers;

namespace HomeWork1.Pages.Products
{
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public Product ProductToDelete { get; set; } = new Product();

        public void OnGet(int Id)
        {
            var product = FakeDatabase._products.FirstOrDefault(x => x.Id == Id);
            if (product != null)
            {
                ProductToDelete = product;
            }
        }

        public IActionResult OnPost()
        {
            var product = FakeDatabase._products.FirstOrDefault(x => x.Id == ProductToDelete.Id);
            if (product != null)
            {
                FakeDatabase._products.Remove(product);
                TempData["Response"] = "Товар удален";
            }
            else
            {
                TempData["Response"] = "Товар не найден";
            }

            return RedirectToPage("Index");
        }
    }
}