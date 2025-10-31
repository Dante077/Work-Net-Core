using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HomeWork1.Pages
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        // 1. Рандомная цифра от 1 до 10
        [HttpGet("Random")]
        public IActionResult OnGetRandomNumber()
        {
            var random = new Random();
            return Ok(random.Next(1, 11));
        }

        // 2. Сложение 2 строк
        [HttpGet("String")]
        public IActionResult OnGetStroki()
        {
            var hello = "Привет";
            var world = "Мир!";
            return Ok(hello + " " + world);
        }

        // 3. Умножение введённого числа на 2
        [HttpGet("X2")]
        public IActionResult OnGetX2(int number)
        {
            var result = number * 2;
            return Ok(result);
        }
    }
}