using HomeWork1.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HomeWork1.Pages.Products
{
    public class EditClassModel : PageModel
    {
        [BindProperty]
        public Product MyProduct { get; set; } = new Product();

        public void OnGet(int Id)
        {
            try
            {
                var localproduct = FakeDatabase._products.FirstOrDefault(x => x.Id == Id);
                if (localproduct == null)
                {
                    throw new Exception("Товар с таким ID не найден");
                }

                MyProduct = localproduct;
            }
            catch (Exception ex)
            {
                TempData["Response"] = $"Ошибка: {ex.Message}";
            }
        }

        public IActionResult OnPost()
        {
            try
            {
                if (MyProduct.Price < 1000)
                {
                    TempData["Response"] = "Ошибка: цена не может быть меньше 1000";
                    return Page();
                }

                var localproduct = FakeDatabase._products.FirstOrDefault(x => x.Id == MyProduct.Id);
                if (localproduct == null)
                {
                    throw new Exception("Товар не найден");
                }

                localproduct.Name = MyProduct.Name;
                localproduct.Code = MyProduct.Code;
                localproduct.Price = MyProduct.Price;
                localproduct.Category = MyProduct.Category;
                localproduct.Description = MyProduct.Description;

                TempData["Response"] = "Товар отредактирован";
            }
            catch (Exception ex)
            {
                TempData["Response"] = $"Ошибка: {ex.Message}";
                return Page();
            }

            return RedirectToPage("Index");
        }
    }
}