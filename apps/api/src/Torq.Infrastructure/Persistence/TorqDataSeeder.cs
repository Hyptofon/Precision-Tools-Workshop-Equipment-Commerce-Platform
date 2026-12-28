using Microsoft.EntityFrameworkCore;
using Torq.Domain.Entities;
using Torq.Domain.Enums;

namespace Torq.Infrastructure.Persistence;

/// <summary>
/// Deterministic seed data (3 users, 4 categories, 4 brands, 16 products including
/// <c>stock=1</c> for concurrency overselling tests and <c>stock=0</c> for out-of-stock scenarios).
/// </summary>
public static class TorqDataSeeder
{
    public const string CustomerEmail = "customer@torq.dev";
    public const string Customer2Email = "customer2@torq.dev";
    public const string AdminEmail = "admin@torq.dev";
    public const string SeedPassword = "TorqPassword123!";

    public static readonly Guid CustomerId = Guid.Parse("00000000-0000-7000-8000-000000000001");
    public static readonly Guid Customer2Id = Guid.Parse("00000000-0000-7000-8000-000000000002");
    public static readonly Guid AdminId = Guid.Parse("00000000-0000-7000-8000-000000000003");

    public static readonly Guid CatPowerTools = Guid.Parse("00000000-0000-7000-8100-000000000001");
    public static readonly Guid CatHandTools = Guid.Parse("00000000-0000-7000-8100-000000000002");
    public static readonly Guid CatMeasuring = Guid.Parse("00000000-0000-7000-8100-000000000003");
    public static readonly Guid CatWorkshop = Guid.Parse("00000000-0000-7000-8100-000000000004");

    public static readonly Guid BrandBosch = Guid.Parse("00000000-0000-7000-8200-000000000001");
    public static readonly Guid BrandMakita = Guid.Parse("00000000-0000-7000-8200-000000000002");
    public static readonly Guid BrandDeWalt = Guid.Parse("00000000-0000-7000-8200-000000000003");
    public static readonly Guid BrandKnipex = Guid.Parse("00000000-0000-7000-8200-000000000004");

    public static async Task SeedAsync(TorqDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(SeedPassword, workFactor: 11);

        var users = new[]
        {
            User.CreateSeeded(CustomerId, CustomerEmail, passwordHash, "Олексій Коваленко", UserRole.Customer),
            User.CreateSeeded(Customer2Id, Customer2Email, passwordHash, "Марія Петренко", UserRole.Customer),
            User.CreateSeeded(AdminId, AdminEmail, passwordHash, "Адміністратор TORQ", UserRole.Admin)
        };

        var categories = new[]
        {
            Category.Create("Електроінструмент", "power-tools", CatPowerTools),
            Category.Create("Ручний інструмент", "hand-tools", CatHandTools),
            Category.Create("Вимірювальний інструмент", "measuring-tools", CatMeasuring),
            Category.Create("Обладнання для майстерні", "workshop-equipment", CatWorkshop)
        };

        var brands = new[]
        {
            Brand.Create("Bosch", "bosch", BrandBosch),
            Brand.Create("Makita", "makita", BrandMakita),
            Brand.Create("DeWalt", "dewalt", BrandDeWalt),
            Brand.Create("Knipex", "knipex", BrandKnipex)
        };

        var products = new[]
        {
            Product.Create("TRQ-BSC-18V50", "bosch-gsr-18v-50", "Bosch GSR 18V-50 — Дриль-шуруповерт",
                "Безщітковий акумуляторний дриль-шуруповерт 18 В із крутним моментом 50 Нм.",
                "Професійний дриль-шуруповерт серії Bosch Heavy Duty з металевим патроном 13 мм, двома швидкостями та світлодіодним підсвічуванням.",
                4500.00m, 25, CatPowerTools, BrandBosch, "/images/products/bosch-gsr-18v-50.svg", "Акумуляторний дриль-шуруповерт Bosch GSR 18V-50"),
            Product.Create("TRQ-MKT-HR2470", "makita-hr2470", "Makita HR2470 — Перфоратор SDS-Plus",
                "Трирежимний перфоратор 780 Вт для бетону, цегли та металу.",
                "Надійний перфоратор Makita HR2470 з енергією удару 2.4 Дж, запобіжною муфтою та пилозахищеним патроном. Остання одиниця на складі.",
                5290.00m, 1, CatPowerTools, BrandMakita, "/images/products/makita-hr2470.svg", "Перфоратор Makita HR2470 SDS-Plus"),
            Product.Create("TRQ-DWT-DCD791", "dewalt-dcd791nt", "DeWalt DCD791NT — Компактний шуруповерт",
                "Безщітковий шуруповерт 18 В XR у кейсі TSTAK.",
                "Компактний та збалансований шуруповерт із 2-швидкісним металевим редуктором і яскравим 3-режимним LED-ліхтарем.",
                6450.00m, 14, CatPowerTools, BrandDeWalt, "/images/products/dewalt-dcd791nt.svg", "Шуруповерт DeWalt DCD791NT"),
            Product.Create("TRQ-BSC-GWS9125", "bosch-gws-9-125-s", "Bosch GWS 9-125 S — Кутова шліфмашина",
                "Болгарка 900 Вт із регулюванням обертів 2800–11000 об/хв.",
                "Зручна кутова шліфмашина для точного різання та шліфування металу з захистом від повторного пуску.",
                2890.00m, 30, CatPowerTools, BrandBosch, "/images/products/bosch-gws-9-125-s.svg", "Кутова шліфмашина Bosch GWS 9-125 S"),
            Product.Create("TRQ-KNP-8701250", "knipex-cobra-250", "Knipex Cobra 87 01 250 — Кліщі сантехнічні",
                "Високотехнологічні трубні кліщі 250 мм із кнопковим регулюванням.",
                "Хромованадієва електросталь, загартовані зубці 61 HRC, самозатискна конструкція для труб і гайок.",
                1650.00m, 40, CatHandTools, BrandKnipex, "/images/products/knipex-cobra-250.svg", "Сантехнічні кліщі Knipex Cobra 250 мм"),
            Product.Create("TRQ-KNP-0302180", "knipex-pliers-180", "Knipex 03 02 180 — Комбіновані плоскогубці",
                "Універсальні плоскогубці 180 мм із двокомпонентними ручками.",
                "Різальні кромки для м'якого, твердого дроту та мідного кабелю; ергономічне покриття рукояток.",
                1190.00m, 35, CatHandTools, BrandKnipex, "/images/products/knipex-pliers-180.svg", "Комбіновані плоскогубці Knipex 180 мм"),
            Product.Create("TRQ-DWT-DWHT0", "dewalt-hammer-567g", "DeWalt DWHT0-51054 — Молоток столярний 567 г",
                "Цільнокований сталевий молоток із магнітним тримачем цвяхів.",
                "Балансована конструкція для мінімальної віддачі та комфортної тривалої роботи на об'єкті.",
                1390.00m, 18, CatHandTools, BrandDeWalt, "/images/products/dewalt-hammer.svg", "Столярний молоток DeWalt 567 г"),
            Product.Create("TRQ-MKT-E10883", "makita-socket-set-221", "Makita E-10883 — Набір інструментів 221 од.",
                "Повний кейс головок, ключів і біт для автосервісу та монтажу.",
                "Комплект із хромованадієвої сталі у міцному ударостійкому кейсі з металевими защіпками.",
                5890.00m, 9, CatHandTools, BrandMakita, "/images/products/makita-socket-set.svg", "Набір інструментів Makita 221 одиниця"),
            Product.Create("TRQ-BSC-GLL380", "bosch-gll-3-80", "Bosch GLL 3-80 — Лазерний рівень 3×360°",
                "Три площини 360° для точного розмічання всередині приміщень.",
                "Робочий діапазон до 30 м (до 120 м із приймачем), точність ±0.3 мм/м, захист IP54.",
                11200.00m, 6, CatMeasuring, BrandBosch, "/images/products/bosch-gll-3-80.svg", "Лазерний рівень Bosch GLL 3-80"),
            Product.Create("TRQ-BSC-GLM5027", "bosch-glm-50-27-cg", "Bosch GLM 50-27 CG — Лазерний далекомір",
                "Зелений лазер із Bluetooth та захистом IP65 до 50 метрів.",
                "Відмінна видимість променя на яскравому світлі, ударостійкий корпус із гумовим покриттям.",
                5450.00m, 12, CatMeasuring, BrandBosch, "/images/products/bosch-glm-50-27.svg", "Лазерний далекомір Bosch GLM 50-27 CG"),
            Product.Create("TRQ-DWT-DW03050", "dewalt-dw03050-laser", "DeWalt DW03050 — Цифрова рулетка 50 м",
                "Компактний далекомір із пам'яттю останніх 5 вимірювань.",
                "Підходить для швидкого розрахунку площі, об'єму та непрямих вимірів за теоремою Піфагора.",
                3150.00m, 20, CatMeasuring, BrandDeWalt, "/images/products/dewalt-dw03050.svg", "Лазерна рулетка DeWalt DW03050"),
            Product.Create("TRQ-KNP-9000", "knipex-caliper-150", "Knipex Digital 150 — Штангенциркуль цифровий",
                "Точний цифровий вимір із кроком 0.01 мм та нержавіючою шкалою.",
                "Великий РК-дисплей, обнулення в будь-якій точці, зручний пластиковий футляр у комплекті.",
                2150.00m, 15, CatMeasuring, BrandKnipex, "/images/products/knipex-caliper.svg", "Цифровий штангенциркуль Knipex 150 мм"),
            Product.Create("TRQ-BSC-PWB600", "bosch-pwb-600", "Bosch PWB 600 — Складний верстак",
                "Мобільний робочий стіл із бамбуковою стільницею та затискачами.",
                "Максимальне навантаження до 200 кг, складається за кілька секунд для зберігання чи транспортування.",
                6190.00m, 8, CatWorkshop, BrandBosch, "/images/products/bosch-pwb-600.svg", "Складний верстак Bosch PWB 600"),
            Product.Create("TRQ-MKT-VC2512L", "makita-vc2512l-vac", "Makita VC2512L — Будівельний пилосос",
                "Пилосос сухого та вологого прибирання 1000 Вт, бак 25 л.",
                "Клас пилу L, система очищення фільтра Push & Clean та розетка для синхронного запуску інструмента.",
                7890.00m, 5, CatWorkshop, BrandMakita, "/images/products/makita-vc2512l.svg", "Будівельний пилосос Makita VC2512L"),
            Product.Create("TRQ-DWT-DWST1", "dewalt-tstak-tower", "DeWalt TSTAK Tower — Модульна система зберігання",
                "Триярусна стійка на колесах для інструментів і витратних матеріалів.",
                "Сумісна з усіма модулями TSTAK, телескопічна ручка та захист від пилу й вологи IP54.",
                8490.00m, 11, CatWorkshop, BrandDeWalt, "/images/products/dewalt-tstak.svg", "Система зберігання DeWalt TSTAK Tower"),
            Product.Create("TRQ-MKT-DDF486", "makita-ddf486z-pro", "Makita DDF486Z — Дриль-шуруповерт (архівний)",
                "Потужний безщітковий шуруповерт 130 Нм. Тимчасово немає в наявності.",
                "Промисловий інструмент для надскладних завдань, поставляється без акумуляторів. Товар для перевірки OutOfStock.",
                7490.00m, 0, CatPowerTools, BrandMakita, "/images/products/makita-ddf486z.svg", "Шуруповерт Makita DDF486Z (немає в наявності)")
        };

        await db.Users.AddRangeAsync(users, cancellationToken);
        await db.Categories.AddRangeAsync(categories, cancellationToken);
        await db.Brands.AddRangeAsync(brands, cancellationToken);
        await db.Products.AddRangeAsync(products, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }
}
