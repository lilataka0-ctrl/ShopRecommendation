using Shop.Data.Models;

namespace Shop.Data.Seed
{
    public static class DataSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            if (context.Products.Any())
                return;

            var products = new List<Product>
            {
                // ============================================================
                // 1. СМАРТФОНЫ (12 товаров)
                // ============================================================
                new Product { Name = "Apple iPhone 15 Pro Max", Description = "6.7-дюймовый OLED, A17 Pro, 48MP, 256GB", Price = 119990m, Category = "Смартфоны", StockQuantity = 25, ImageUrl = "", AverageRating = 4.9, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Samsung Galaxy S24 Ultra", Description = "6.8-дюймовый Dynamic AMOLED, Snapdragon 8 Gen 3, 200MP, 512GB", Price = 109990m, Category = "Смартфоны", StockQuantity = 20, ImageUrl = "", AverageRating = 4.8, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Xiaomi 14 Pro", Description = "6.73-дюймовый AMOLED, Snapdragon 8 Gen 3, 50MP, 256GB", Price = 69990m, Category = "Смартфоны", StockQuantity = 30, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Google Pixel 8 Pro", Description = "6.7-дюймовый OLED, Tensor G3, 50MP, 128GB", Price = 89990m, Category = "Смартфоны", StockQuantity = 15, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Nothing Phone 2", Description = "6.7-дюймовый OLED, Snapdragon 8+ Gen 1, 50MP, 256GB", Price = 49990m, Category = "Смартфоны", StockQuantity = 20, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "OnePlus 12", Description = "6.82-дюймовый AMOLED, Snapdragon 8 Gen 3, 50MP, 256GB", Price = 79990m, Category = "Смартфоны", StockQuantity = 18, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Sony Xperia 1 V", Description = "6.5-дюймовый 4K OLED, Snapdragon 8 Gen 2, 48MP, 256GB", Price = 89990m, Category = "Смартфоны", StockQuantity = 10, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "ASUS Zenfone 10", Description = "5.9-дюймовый AMOLED, Snapdragon 8 Gen 2, 50MP, 128GB", Price = 59990m, Category = "Смартфоны", StockQuantity = 12, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Motorola Edge 40 Pro", Description = "6.67-дюймовый OLED, Snapdragon 8 Gen 2, 50MP, 256GB", Price = 64990m, Category = "Смартфоны", StockQuantity = 14, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Realme GT 5 Pro", Description = "6.78-дюймовый AMOLED, Snapdragon 8 Gen 3, 50MP, 256GB", Price = 54990m, Category = "Смартфоны", StockQuantity = 16, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Vivo X100 Pro", Description = "6.78-дюймовый AMOLED, Dimensity 9300, 50MP, 256GB", Price = 74990m, Category = "Смартфоны", StockQuantity = 11, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Honor Magic 6 Pro", Description = "6.8-дюймовый OLED, Snapdragon 8 Gen 3, 50MP, 256GB", Price = 79990m, Category = "Смартфоны", StockQuantity = 13, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },

                // ============================================================
                // 2. НОУТБУКИ (11 товаров)
                // ============================================================
                new Product { Name = "Apple MacBook Pro 16 M3 Pro", Description = "M3 Pro, 18GB RAM, 512GB SSD, 16.2-дюймовый Liquid Retina XDR", Price = 249990m, Category = "Ноутбуки", StockQuantity = 10, ImageUrl = "", AverageRating = 4.9, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "ASUS ROG Zephyrus G16", Description = "Intel Core Ultra 9, RTX 4070, 32GB RAM, 1TB SSD, 16-дюймовый OLED", Price = 159990m, Category = "Ноутбуки", StockQuantity = 8, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Lenovo ThinkPad X1 Carbon Gen 12", Description = "Intel Core Ultra 7, 16GB RAM, 512GB SSD, 14-дюймовый IPS", Price = 129990m, Category = "Ноутбуки", StockQuantity = 12, ImageUrl = "", AverageRating = 4.8, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Dell XPS 16", Description = "Intel Core Ultra 7, RTX 4060, 32GB RAM, 1TB SSD, 16-дюймовый OLED", Price = 139990m, Category = "Ноутбуки", StockQuantity = 7, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "HP Spectre x360 16", Description = "Intel Core Ultra 7, 16GB RAM, 1TB SSD, 16-дюймовый OLED, 2-в-1", Price = 119990m, Category = "Ноутбуки", StockQuantity = 9, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Acer Swift Go 14", Description = "Intel Core Ultra 5, 16GB RAM, 512GB SSD, 14-дюймовый OLED", Price = 69990m, Category = "Ноутбуки", StockQuantity = 15, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "MSI Stealth 16 Studio", Description = "Intel Core i9, RTX 4070, 32GB RAM, 1TB SSD, 16-дюймовый QHD+", Price = 189990m, Category = "Ноутбуки", StockQuantity = 6, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Samsung Galaxy Book 4 Ultra", Description = "Intel Core Ultra 9, RTX 4070, 32GB RAM, 1TB SSD, 16-дюймовый AMOLED", Price = 169990m, Category = "Ноутбуки", StockQuantity = 8, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Microsoft Surface Laptop Studio 2", Description = "Intel Core i7, RTX 4050, 16GB RAM, 512GB SSD, 14.4-дюймовый Touch", Price = 149990m, Category = "Ноутбуки", StockQuantity = 7, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Gigabyte Aorus 17", Description = "Intel Core i9, RTX 4080, 32GB RAM, 1TB SSD, 17.3-дюймовый QHD", Price = 199990m, Category = "Ноутбуки", StockQuantity = 5, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Huawei MateBook 16s", Description = "Intel Core i9, 32GB RAM, 1TB SSD, 16-дюймовый 3K Touch", Price = 99990m, Category = "Ноутбуки", StockQuantity = 10, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },

                // ============================================================
                // 3. АУДИО (10 товаров)
                // ============================================================
                new Product { Name = "Apple AirPods Max", Description = "Беспроводные наушники, активное шумоподавление, пространственное аудио", Price = 39990m, Category = "Аудио", StockQuantity = 20, ImageUrl = "", AverageRating = 4.8, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Sony WH-1000XM5", Description = "Беспроводные наушники, LDAC, шумоподавление, до 30 часов работы", Price = 27990m, Category = "Аудио", StockQuantity = 25, ImageUrl = "", AverageRating = 4.9, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Bose QuietComfort Ultra", Description = "Беспроводные наушники, активное шумоподавление, пространственное аудио", Price = 32990m, Category = "Аудио", StockQuantity = 18, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Sennheiser Momentum 4", Description = "Беспроводные наушники, aptX Adaptive, 60 часов работы", Price = 24990m, Category = "Аудио", StockQuantity = 15, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "JBL Tune 770NC", Description = "Беспроводные наушники, активное шумоподавление, до 70 часов работы", Price = 9990m, Category = "Аудио", StockQuantity = 30, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Anker Soundcore Life Q30", Description = "Беспроводные наушники, гибридное шумоподавление, до 40 часов работы", Price = 6990m, Category = "Аудио", StockQuantity = 35, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Bowers & Wilkins Px7 S2e", Description = "Беспроводные наушники, высокое разрешение, шумоподавление, 30 часов", Price = 34990m, Category = "Аудио", StockQuantity = 12, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Sony WF-1000XM5", Description = "Беспроводные наушники, шумоподавление, LDAC, до 24 часов работы", Price = 24990m, Category = "Аудио", StockQuantity = 22, ImageUrl = "", AverageRating = 4.8, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Samsung Galaxy Buds 3 Pro", Description = "Беспроводные наушники, ANC, пространственное аудио, защита IP57", Price = 18990m, Category = "Аудио", StockQuantity = 20, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Nothing Ear 2", Description = "Беспроводные наушники, адаптивное шумоподавление, до 36 часов работы", Price = 13990m, Category = "Аудио", StockQuantity = 18, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },

                // ============================================================
                // 4. КОМПЬЮТЕРНЫЕ АКСЕССУАРЫ (12 товаров)
                // ============================================================
                new Product { Name = "Logitech MX Master 3S", Description = "Беспроводная мышь, 8K DPI, бесшумные клики, USB-C зарядка", Price = 7990m, Category = "Компьютерные аксессуары", StockQuantity = 35, ImageUrl = "", AverageRating = 4.9, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Logitech MX Mechanical", Description = "Механическая клавиатура, беспроводная, подсветка", Price = 9990m, Category = "Компьютерные аксессуары", StockQuantity = 30, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Keychron K8 Pro", Description = "Механическая клавиатура, Hot-Swap, Bluetooth, RGB подсветка", Price = 7990m, Category = "Компьютерные аксессуары", StockQuantity = 25, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Razer BlackWidow V4 Pro", Description = "Механическая клавиатура, Razer Chroma, USB-C, подставка для рук", Price = 12990m, Category = "Компьютерные аксессуары", StockQuantity = 20, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Razer DeathAdder V3 Pro", Description = "Беспроводная мышь, 30K DPI, 63 грамма, оптические переключатели", Price = 9990m, Category = "Компьютерные аксессуары", StockQuantity = 25, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Logitech G502 Hero", Description = "Игровая мышь, сенсор Hero 25K, 11 программируемых кнопок, RGB", Price = 5990m, Category = "Компьютерные аксессуары", StockQuantity = 40, ImageUrl = "", AverageRating = 4.8, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "HyperX Alloy Origins", Description = "Механическая клавиатура, RGB подсветка, алюминиевый корпус", Price = 8990m, Category = "Компьютерные аксессуары", StockQuantity = 22, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "SteelSeries Arctis Nova Pro", Description = "Игровые наушники, Hi-Fi звук, активное шумоподавление", Price = 19990m, Category = "Компьютерные аксессуары", StockQuantity = 15, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Elgato Stream Deck", Description = "Панель управления с 15 программируемыми кнопками для стримеров", Price = 14990m, Category = "Компьютерные аксессуары", StockQuantity = 10, ImageUrl = "", AverageRating = 4.8, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Ugreen 100W GaN зарядка", Description = "4 порта, технология GaN III, быстрая зарядка, компактная", Price = 2990m, Category = "Компьютерные аксессуары", StockQuantity = 50, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Anker 10-портовый USB-хаб", Description = "10 портов USB 3.0, внешнее питание, быстрая зарядка", Price = 3990m, Category = "Компьютерные аксессуары", StockQuantity = 30, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Xiaomi Mi Portable Mouse", Description = "Беспроводная мышь, металлический корпус, тихие клики", Price = 1990m, Category = "Компьютерные аксессуары", StockQuantity = 45, ImageUrl = "", AverageRating = 4.2, PurchaseCount = 0, CreatedAt = DateTime.Now },

                // ============================================================
                // 5. КНИГИ (12 товаров)
                // ============================================================
                new Product { Name = "Чистый код", Description = "Роберт Мартин. Искусство программирования", Price = 899m, Category = "Книги", StockQuantity = 30, ImageUrl = "", AverageRating = 4.9, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Изучаем Python", Description = "Эрик Мэтиз. Самоучитель по Python для начинающих", Price = 799m, Category = "Книги", StockQuantity = 25, ImageUrl = "", AverageRating = 4.8, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Дизайн повседневных вещей", Description = "Дон Норман. Принципы дизайна", Price = 699m, Category = "Книги", StockQuantity = 20, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Совершенный код", Description = "Стив Макконнелл. Мастер-класс программирования", Price = 999m, Category = "Книги", StockQuantity = 22, ImageUrl = "", AverageRating = 4.9, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Python. К вершинам мастерства", Description = "Лучано Рамальо. Глубокое погружение в Python", Price = 1299m, Category = "Книги", StockQuantity = 18, ImageUrl = "", AverageRating = 4.8, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Изучаем Java", Description = "Кэти Сьерра. Полное руководство по Java", Price = 899m, Category = "Книги", StockQuantity = 20, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Алгоритмы и структуры данных", Description = "Роберт Седжвик. Классическое руководство", Price = 1499m, Category = "Книги", StockQuantity = 15, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "JavaScript. Реактивный подход", Description = "Кайл Симпсон. Продвинутые техники JavaScript", Price = 799m, Category = "Книги", StockQuantity = 20, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Бизнес с нуля", Description = "Эрик Рис. Lean Startup. Как создавать бизнес", Price = 899m, Category = "Книги", StockQuantity = 25, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Искусство войны", Description = "Сунь-Цзы. Стратегия и тактика", Price = 399m, Category = "Книги", StockQuantity = 40, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "1984", Description = "Джордж Оруэлл. Классическая антиутопия", Price = 499m, Category = "Книги", StockQuantity = 35, ImageUrl = "", AverageRating = 4.9, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Мастер и Маргарита", Description = "Михаил Булгаков. Великий роман", Price = 599m, Category = "Книги", StockQuantity = 30, ImageUrl = "", AverageRating = 4.8, PurchaseCount = 0, CreatedAt = DateTime.Now },

                // ============================================================
                // 6. ОДЕЖДА (12 товаров)
                // ============================================================
                new Product { Name = "Футболка хлопковая классическая", Description = "100% хлопок, унисекс, размеры от S до XXL", Price = 990m, Category = "Одежда", StockQuantity = 60, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Толстовка с капюшоном", Description = "Хлопок и полиэстер, унисекс, размеры от S до XXL", Price = 1990m, Category = "Одежда", StockQuantity = 40, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Куртка демисезонная", Description = "Водонепроницаемая, ветрозащитная, размеры от M до XL", Price = 4990m, Category = "Одежда", StockQuantity = 20, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Джинсы классические", Description = "Хлопок, унисекс, размеры от 30 до 42", Price = 2990m, Category = "Одежда", StockQuantity = 35, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Пальто зимнее", Description = "Шерсть и полиэстер, мужское и женское, размеры от S до XL", Price = 7990m, Category = "Одежда", StockQuantity = 15, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Шорты спортивные", Description = "Полиэстер, унисекс, размеры от S до XL", Price = 1290m, Category = "Одежда", StockQuantity = 40, ImageUrl = "", AverageRating = 4.2, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Худи оверсайз", Description = "Хлопок, унисекс, размеры от S до XXL", Price = 2490m, Category = "Одежда", StockQuantity = 30, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Рубашка поло", Description = "Хлопок, мужская, размеры от S до XXL", Price = 1490m, Category = "Одежда", StockQuantity = 35, ImageUrl = "", AverageRating = 4.2, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Свитер шерстяной", Description = "Шерсть, унисекс, размеры от S до XL", Price = 3990m, Category = "Одежда", StockQuantity = 25, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Брюки чинос", Description = "Хлопок, мужские и женские, размеры от 30 до 40", Price = 2990m, Category = "Одежда", StockQuantity = 30, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Жилет утепленный", Description = "Полиэстер, унисекс, размеры от S до XL", Price = 3490m, Category = "Одежда", StockQuantity = 20, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Платье летнее", Description = "Вискоза, женское, размеры от S до L", Price = 2990m, Category = "Одежда", StockQuantity = 25, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },

                // ============================================================
                // 7. ОБУВЬ (11 товаров)
                // ============================================================
                new Product { Name = "Nike Air Max 90", Description = "Мужские кроссовки, цвет белый и чёрный, размеры от 40 до 46", Price = 7990m, Category = "Обувь", StockQuantity = 30, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Adidas Ultraboost 22", Description = "Мужские кроссовки, цвет чёрный, размеры от 40 до 46", Price = 8990m, Category = "Обувь", StockQuantity = 25, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Converse Chuck 70", Description = "Унисекс кеды, цвет белый, размеры от 36 до 45", Price = 4990m, Category = "Обувь", StockQuantity = 30, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "New Balance 574", Description = "Унисекс кроссовки, цвет серый, размеры от 36 до 45", Price = 6990m, Category = "Обувь", StockQuantity = 22, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Puma RS-X", Description = "Мужские кроссовки, цвет белый и синий, размеры от 40 до 46", Price = 5990m, Category = "Обувь", StockQuantity = 20, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Reebok Club C 85", Description = "Унисекс кроссовки, цвет белый, размеры от 36 до 45", Price = 4990m, Category = "Обувь", StockQuantity = 25, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Asics Gel-Kayano 30", Description = "Мужские и женские беговые кроссовки, размеры от 36 до 46", Price = 9990m, Category = "Обувь", StockQuantity = 18, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Hoka Bondi 8", Description = "Мужские и женские беговые кроссовки, максимальная амортизация", Price = 10990m, Category = "Обувь", StockQuantity = 15, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Timberland 6-Inch Boot", Description = "Мужские и женские ботинки, кожа, размеры от 36 до 46", Price = 12990m, Category = "Обувь", StockQuantity = 12, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Dr. Martens 1460", Description = "Унисекс ботинки, кожа, размеры от 36 до 46", Price = 11990m, Category = "Обувь", StockQuantity = 14, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Vans Old Skool", Description = "Унисекс кеды, размеры от 36 до 45", Price = 3990m, Category = "Обувь", StockQuantity = 28, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },

                // ============================================================
                // 8. ДОМАШНЯЯ ТЕХНИКА (11 товаров)
                // ============================================================
                new Product { Name = "Xiaomi Roborock S8 Pro Ultra", Description = "Робот-пылесос, влажная и сухая уборка, самоочистка", Price = 69990m, Category = "Домашняя техника", StockQuantity = 8, ImageUrl = "", AverageRating = 4.9, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Roomba J7+", Description = "Робот-пылесос, умная навигация, самоочистка, распознавание препятствий", Price = 59990m, Category = "Домашняя техника", StockQuantity = 6, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Xiaomi Smartmi увлажнитель", Description = "5 литров, ультразвуковой, управление со смартфона", Price = 8990m, Category = "Домашняя техника", StockQuantity = 20, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Xiaomi Air Purifier 4 Pro", Description = "Очиститель воздуха, CADR 500, HEPA-фильтр, управление со смартфона", Price = 14990m, Category = "Домашняя техника", StockQuantity = 15, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Dyson V15 Detect", Description = "Беспроводной пылесос, лазерный луч, до 60 минут работы", Price = 49990m, Category = "Домашняя техника", StockQuantity = 8, ImageUrl = "", AverageRating = 4.8, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Philips Airfryer XXL", Description = "Аэрогриль, 6 литров, 7 режимов, приготовление без масла", Price = 19990m, Category = "Домашняя техника", StockQuantity = 12, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Bosch стиральная машина", Description = "7 кг, 1200 об/мин, инверторный двигатель, серия 4", Price = 34990m, Category = "Домашняя техника", StockQuantity = 10, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "LG 43-дюймовый телевизор", Description = "43 дюйма, 4K UHD, Smart TV, WebOS", Price = 29990m, Category = "Домашняя техника", StockQuantity = 12, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Samsung Soundbar Q60C", Description = "3.1 канала, 300 Вт, беспроводной сабвуфер", Price = 24990m, Category = "Домашняя техника", StockQuantity = 10, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Redmond RMC-M90 мультиварка", Description = "5 литров, 800 Вт, 50 программ приготовления", Price = 4990m, Category = "Домашняя техника", StockQuantity = 18, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "DeLonghi Magnifica S кофемашина", Description = "Рожковая, 1450 Вт, 15 бар, капучинатор", Price = 29990m, Category = "Домашняя техника", StockQuantity = 8, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },

                // ============================================================
                // 9. ГАДЖЕТЫ (11 товаров)
                // ============================================================
                new Product { Name = "Xiaomi Smart Band 9", Description = "AMOLED-экран, контроль пульса, сна, до 16 дней работы", Price = 3990m, Category = "Гаджеты", StockQuantity = 50, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Apple Watch Series 9", Description = "Always-On OLED, ECG, GPS, S9 чип", Price = 39990m, Category = "Гаджеты", StockQuantity = 20, ImageUrl = "", AverageRating = 4.8, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Samsung Galaxy Watch 6 Classic", Description = "Super AMOLED, ECG, GPS, вращающийся безель", Price = 29990m, Category = "Гаджеты", StockQuantity = 18, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Garmin Forerunner 265", Description = "GPS, пульсоксиметр, до 13 дней работы", Price = 44990m, Category = "Гаджеты", StockQuantity = 12, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Xiaomi Mi Band 8", Description = "AMOLED-экран, пульсометр, до 16 дней работы", Price = 2990m, Category = "Гаджеты", StockQuantity = 45, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Huawei Watch GT 4", Description = "AMOLED, GPS, пульсометр, до 14 дней работы", Price = 24990m, Category = "Гаджеты", StockQuantity = 15, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Amazfit T-Rex 2", Description = "Умные часы, ударопрочные, GPS, до 24 дней работы", Price = 19990m, Category = "Гаджеты", StockQuantity = 14, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Google Pixel Watch 2", Description = "AMOLED, Fitbit, GPS, до 24 часов работы", Price = 24990m, Category = "Гаджеты", StockQuantity = 12, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Xiaomi Electric Scooter 4 Pro", Description = "25 км/ч, 45 км пробега, 10-дюймовые колёса", Price = 49990m, Category = "Гаджеты", StockQuantity = 8, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Dyson Supersonic фен", Description = "Интеллектуальный контроль температуры, 4 насадки", Price = 39990m, Category = "Гаджеты", StockQuantity = 10, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Philips OneBlade", Description = "Триммер, 14 дней работы, водонепроницаемый", Price = 3990m, Category = "Гаджеты", StockQuantity = 25, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },

                // ============================================================
                // 10. МОНИТОРЫ (11 товаров)
                // ============================================================
                new Product { Name = "Samsung Odyssey G9", Description = "49-дюймовый QLED, 5120x1440, 240 Гц, изогнутый", Price = 129990m, Category = "Мониторы", StockQuantity = 5, ImageUrl = "", AverageRating = 4.8, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "LG UltraGear 45GR95QE", Description = "45-дюймовый OLED, 3440x1440, 240 Гц, изогнутый", Price = 99990m, Category = "Мониторы", StockQuantity = 6, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "ASUS ROG Swift PG32UCDM", Description = "32-дюймовый OLED, 3840x2160, 240 Гц, HDR400", Price = 119990m, Category = "Мониторы", StockQuantity = 4, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Dell UltraSharp U3223QE", Description = "32-дюймовый IPS, 3840x2160, 60 Гц, USB-C", Price = 69990m, Category = "Мониторы", StockQuantity = 10, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Acer Predator X27U", Description = "27-дюймовый OLED, 2560x1440, 240 Гц, HDR400", Price = 69990m, Category = "Мониторы", StockQuantity = 8, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "MSI MPG 321URX", Description = "32-дюймовый OLED, 3840x2160, 240 Гц, HDR400", Price = 89990m, Category = "Мониторы", StockQuantity = 6, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "BenQ PD3225U", Description = "32-дюймовый 4K, IPS, 95% DCI-P3, USB-C", Price = 79990m, Category = "Мониторы", StockQuantity = 8, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Gigabyte M28U", Description = "28-дюймовый 4K, IPS, 144 Гц, HDR400", Price = 49990m, Category = "Мониторы", StockQuantity = 10, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Samsung Odyssey G5", Description = "27-дюймовый QHD, 165 Гц, 1 мс, HDR10", Price = 29990m, Category = "Мониторы", StockQuantity = 12, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "LG 27GP850-B", Description = "27-дюймовый QHD, 165 Гц, IPS, HDR400", Price = 34990m, Category = "Мониторы", StockQuantity = 10, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "AOC 24G2SPU", Description = "24-дюймовый Full HD, 165 Гц, IPS, 1 мс", Price = 19990m, Category = "Мониторы", StockQuantity = 15, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },

                // ============================================================
                // 11. ПЛАНШЕТЫ (10 товаров)
                // ============================================================
                new Product { Name = "Apple iPad Pro 12.9", Description = "M2, 12.9-дюймовый Liquid Retina XDR, 128GB, Wi-Fi + Cellular", Price = 99990m, Category = "Планшеты", StockQuantity = 15, ImageUrl = "", AverageRating = 4.9, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Samsung Galaxy Tab S9 Ultra", Description = "14.6-дюймовый Dynamic AMOLED 2X, Snapdragon 8 Gen 2, 256GB", Price = 89990m, Category = "Планшеты", StockQuantity = 12, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Xiaomi Pad 6", Description = "11-дюймовый IPS, Snapdragon 870, 128GB, 120 Гц", Price = 29990m, Category = "Планшеты", StockQuantity = 25, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Apple iPad Air 5", Description = "M1, 10.9-дюймовый Liquid Retina, 64GB, Wi-Fi", Price = 59990m, Category = "Планшеты", StockQuantity = 18, ImageUrl = "", AverageRating = 4.8, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Lenovo Tab P12 Pro", Description = "12.6-дюймовый AMOLED, Snapdragon 870, 256GB", Price = 39990m, Category = "Планшеты", StockQuantity = 12, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Huawei MatePad Pro 13.2", Description = "13.2-дюймовый OLED, Kirin 9000s, 256GB, M-Pencil", Price = 49990m, Category = "Планшеты", StockQuantity = 10, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Samsung Galaxy Tab A8", Description = "10.5-дюймовый IPS, 64GB, универсальный планшет", Price = 19990m, Category = "Планшеты", StockQuantity = 30, ImageUrl = "", AverageRating = 4.2, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Teclast T60", Description = "12-дюймовый IPS, 256GB, Android 13, бюджетный планшет", Price = 14990m, Category = "Планшеты", StockQuantity = 20, ImageUrl = "", AverageRating = 4.1, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Lenovo Tab M10 Plus", Description = "10.6-дюймовый IPS, 128GB, детский режим", Price = 17990m, Category = "Планшеты", StockQuantity = 22, ImageUrl = "", AverageRating = 4.2, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Blackview Tab 16", Description = "11-дюймовый IPS, 256GB, 4G, защищённый планшет", Price = 16990m, Category = "Планшеты", StockQuantity = 16, ImageUrl = "", AverageRating = 4.1, PurchaseCount = 0, CreatedAt = DateTime.Now },

                // ============================================================
                // 12. СЕТЕВОЕ ОБОРУДОВАНИЕ (10 товаров)
                // ============================================================
                new Product { Name = "ASUS RT-AX86U", Description = "Wi-Fi 6 роутер, скорость до 5700 Мбит/с, 4 антенны, MU-MIMO", Price = 12990m, Category = "Сетевое оборудование", StockQuantity = 12, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "TP-Link Archer AX73", Description = "Wi-Fi 6 роутер, скорость до 5400 Мбит/с, 6 антенн", Price = 9990m, Category = "Сетевое оборудование", StockQuantity = 15, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "MikroTik hAP ax3", Description = "Wi-Fi 6 роутер, 5 портов, PoE, RouterOS", Price = 14990m, Category = "Сетевое оборудование", StockQuantity = 10, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "TP-Link Deco X90", Description = "Mesh Wi-Fi 6 система, 2 штуки, до 6000 Мбит/с", Price = 24990m, Category = "Сетевое оборудование", StockQuantity = 8, ImageUrl = "", AverageRating = 4.5, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Asus ZenWiFi XT8", Description = "Mesh Wi-Fi 6 система, 2 штуки, до 6600 Мбит/с", Price = 29990m, Category = "Сетевое оборудование", StockQuantity = 6, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Ubiquiti UniFi Dream Machine", Description = "Сетевой шлюз, Wi-Fi 6, 4 порта, UniFi", Price = 29990m, Category = "Сетевое оборудование", StockQuantity = 8, ImageUrl = "", AverageRating = 4.8, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "TP-Link Archer C80", Description = "Wi-Fi 5 роутер, AC1900, 4 антенны, бюджетный", Price = 4990m, Category = "Сетевое оборудование", StockQuantity = 20, ImageUrl = "", AverageRating = 4.2, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "MikroTik hEX S", Description = "5 портов, PoE, RouterOS, бюджетный сетевой шлюз", Price = 7990m, Category = "Сетевое оборудование", StockQuantity = 15, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "TP-Link RE605X", Description = "Усилитель Wi-Fi 6 сигнала, двухдиапазонный", Price = 5990m, Category = "Сетевое оборудование", StockQuantity = 18, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Zyxel Armor G1", Description = "Wi-Fi 6 роутер, 2.5G порт, игровой", Price = 17990m, Category = "Сетевое оборудование", StockQuantity = 10, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },

                // ============================================================
                // 13. ХРАНЕНИЕ ДАННЫХ (10 товаров)
                // ============================================================
                new Product { Name = "Samsung T9 внешний SSD", Description = "2 ТБ, USB 3.2 Gen 2x2, скорость до 2000 МБ/с", Price = 19990m, Category = "Хранение данных", StockQuantity = 15, ImageUrl = "", AverageRating = 4.8, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "SanDisk Extreme SSD", Description = "1 ТБ, USB 3.2, защита от воды и пыли, до 1050 МБ/с", Price = 12990m, Category = "Хранение данных", StockQuantity = 20, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Kingston DataTraveler Max", Description = "256 ГБ, USB 3.2 Gen 2, скорость до 1000 МБ/с", Price = 3990m, Category = "Хранение данных", StockQuantity = 40, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "WD My Passport HDD", Description = "4 ТБ, USB 3.0, защита паролем", Price = 9990m, Category = "Хранение данных", StockQuantity = 25, ImageUrl = "", AverageRating = 4.4, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Crucial X9 Pro SSD", Description = "1 ТБ, USB 3.2, до 1050 МБ/с, защита IP55", Price = 10990m, Category = "Хранение данных", StockQuantity = 18, ImageUrl = "", AverageRating = 4.6, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Seagate Backup Plus HDD", Description = "2 ТБ, USB 3.0, резервное копирование", Price = 6990m, Category = "Хранение данных", StockQuantity = 30, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Kingston NV2 SSD", Description = "1 ТБ, M.2 NVMe, до 3500 МБ/с", Price = 4990m, Category = "Хранение данных", StockQuantity = 25, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Samsung 990 PRO SSD", Description = "1 ТБ, M.2 NVMe, до 7450 МБ/с", Price = 9990m, Category = "Хранение данных", StockQuantity = 20, ImageUrl = "", AverageRating = 4.7, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "Transcend HDD", Description = "2 ТБ, защита от ударов, USB 3.0", Price = 5990m, Category = "Хранение данных", StockQuantity = 22, ImageUrl = "", AverageRating = 4.2, PurchaseCount = 0, CreatedAt = DateTime.Now },
                new Product { Name = "SanDisk iXpand Flash Drive", Description = "128 ГБ, для iPhone и iPad, USB 3.0", Price = 2990m, Category = "Хранение данных", StockQuantity = 30, ImageUrl = "", AverageRating = 4.3, PurchaseCount = 0, CreatedAt = DateTime.Now },
            };

            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}
