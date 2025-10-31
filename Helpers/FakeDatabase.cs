namespace HomeWork1.Helpers
{
    public static class FakeDatabase
    {
        public static List<Product> _products = new List<Product>()
        {
            new Product {
                Id = 1,
                Name = "Пазл",
                Code = "001",
                Price = 1500,
                Category = "Игры",
                Description = "Пазл 1000 элементов"
            },
            new Product {
                Id = 2,
                Name = "Ёлка",
                Code = "002",
                Price = 3700,
                Category = "Новый Год",
                Description = "Ёлка искусственная"
            },
             new Product {
                Id = 3,
                Name = "Машинка",
                Code = "003",
                Price = 10000,
                Category = "Игрушки для мальчиков",
                Description = "Вездеход"
            },
              new Product {
                Id = 4,
                Name = "Кукла",
                Code = "004",
                Price = 5000,
                Category = "Игрушки для девочек",
                Description = "Кукла Барби"
            },
               new Product {
                Id = 5,
                Name = "Наруто",
                Code = "005",
                Price = 7777,
                Category = "Аниме",
                Description = "Аниме фигурки"
            }
        };
    }
}