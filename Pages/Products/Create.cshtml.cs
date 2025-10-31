using HomeWork1.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HomeWork1.Pages.Products
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Product NewProduct { get; set; } = new Product();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (NewProduct.Price < 1000)
            {
                TempData["Response"] = "Цена не может быть меньше 1000!";
                return Page();
            }

            var newId = FakeDatabase._products.Max(p => p.Id) + 1;
            NewProduct.Id = newId;
            FakeDatabase._products.Add(NewProduct);

            TempData["Response"] = "Товар добавлен";
            return RedirectToPage("Index");
        }
    }
}