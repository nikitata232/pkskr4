using Microsoft.EntityFrameworkCore;
using TouristGuide.Models;

namespace TouristGuide.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<City> Cities { get; set; }
    public DbSet<Attraction> Attractions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<City>().HasData(
            new City
            {
                Id = 1, Name = "Москва", Region = "Центральный федеральный округ",
                Population = 12655000,
                History = "Москва — столица России, основана в 1147 году князем Юрием Долгоруким. " +
                          "На протяжении веков город был центром русской государственности, культуры и православия. " +
                          "В 1812 году пережила нашествие Наполеона, была сожжена и восстановлена. " +
                          "В советское время стала столицей СССР и крупнейшим промышленным центром страны.",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/c/c4/GUM_After_Rain.jpg/1280px-GUM_After_Rain.jpg",
                CoatOfArmsUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6a/Coat_of_Arms_of_Moscow.svg/240px-Coat_of_Arms_of_Moscow.svg.png"
            },
            new City
            {
                Id = 2, Name = "Санкт-Петербург", Region = "Северо-Западный федеральный округ",
                Population = 5601000,
                History = "Санкт-Петербург основан Петром I в 1703 году на берегах Невы. " +
                          "До 1918 года — столица Российской империи. " +
                          "Во время Второй мировой войны выдержал 872-дневную блокаду. " +
                          "Город известен как культурная столица России с богатейшим архитектурным наследием.",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/5/52/Hermitage_museum_2007.jpg/1280px-Hermitage_museum_2007.jpg",
                CoatOfArmsUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9e/Coat_of_Arms_of_Saint_Petersburg_%282003%29.svg/240px-Coat_of_Arms_of_Saint_Petersburg_%282003%29.svg.png"
            },
            new City
            {
                Id = 3, Name = "Казань", Region = "Приволжский федеральный округ",
                Population = 1257000,
                History = "Казань — столица Республики Татарстан, один из крупнейших городов России. " +
                          "Основана в X веке, была столицей Казанского ханства. " +
                          "В 1552 году присоединена к Русскому царству Иваном Грозным. " +
                          "Уникальное сочетание русской и татарской культур делает город особенным.",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/47/Kazan_Kremlin_from_Kazanka_river_2.jpg/1280px-Kazan_Kremlin_from_Kazanka_river_2.jpg",
                CoatOfArmsUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/1/10/Coat_of_arms_of_Kazan.svg/240px-Coat_of_arms_of_Kazan.svg.png"
            }
        );

        modelBuilder.Entity<Attraction>().HasData(
            new Attraction
            {
                Id = 1, CityId = 1, Name = "Красная площадь",
                History = "Красная площадь — главная площадь Москвы, сформировалась в конце XV века при Иване III. " +
                          "Исторически место народных собраний, торговли и государственных церемоний. " +
                          "Включена в список объектов Всемирного наследия ЮНЕСКО в 1990 году.",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/8/85/Red_Square%2C_Moscow.jpg/1280px-Red_Square%2C_Moscow.jpg",
                WorkingHours = "Круглосуточно",
                VisitCost = null
            },
            new Attraction
            {
                Id = 2, CityId = 1, Name = "Московский Кремль",
                History = "Кремль — древнейшая часть Москвы, официальная резиденция Президента России. " +
                          "Первые укрепления появились в 1156 году. Современные кирпичные стены возведены в 1485–1495 годах. " +
                          "На территории — соборы, дворцы, музеи и колокольня Ивана Великого.",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/d/d7/Vodovzvodnaya_Tower_of_Moscow_Kremlin_%28color-corrected%29.jpg/800px-Vodovzvodnaya_Tower_of_Moscow_Kremlin_%28color-corrected%29.jpg",
                WorkingHours = "10:00–17:00, выходной — четверг",
                VisitCost = 700
            },
            new Attraction
            {
                Id = 3, CityId = 2, Name = "Государственный Эрмитаж",
                History = "Эрмитаж — один из крупнейших и наиболее значительных художественных и культурно-исторических музеев мира. " +
                          "Основан в 1764 году императрицей Екатериной II. " +
                          "Коллекция насчитывает более трёх миллионов экспонатов.",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/5/52/Hermitage_museum_2007.jpg/1280px-Hermitage_museum_2007.jpg",
                WorkingHours = "10:30–18:00, пятница и суббота до 21:00, выходной — понедельник",
                VisitCost = 500
            },
            new Attraction
            {
                Id = 4, CityId = 2, Name = "Петергоф",
                History = "Петергоф — дворцово-парковый ансамбль на южном берегу Финского залива. " +
                          "Заложен Петром I в начале XVIII века. " +
                          "Знаменит уникальной системой фонтанов, работающей без насосов благодаря перепаду высот.",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/2/28/Peterhof_Grand_Cascade_2.jpg/1280px-Peterhof_Grand_Cascade_2.jpg",
                WorkingHours = "9:00–20:00 (парки), дворец 10:30–18:00",
                VisitCost = 600
            },
            new Attraction
            {
                Id = 5, CityId = 3, Name = "Казанский Кремль",
                History = "Казанский Кремль — единственный в мире образец татарского зодчества XVI века. " +
                          "Построен после завоевания Казани в 1552 году на месте прежней татарской крепости. " +
                          "Объект Всемирного наследия ЮНЕСКО с 2000 года. " +
                          "На территории — мечеть Кул-Шариф и Благовещенский собор.",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/47/Kazan_Kremlin_from_Kazanka_river_2.jpg/1280px-Kazan_Kremlin_from_Kazanka_river_2.jpg",
                WorkingHours = "8:00–20:00",
                VisitCost = null
            },
            new Attraction
            {
                Id = 6, CityId = 3, Name = "Мечеть Кул-Шариф",
                History = "Мечеть Кул-Шариф — главная джума-мечеть Татарстана, расположена на территории Казанского Кремля. " +
                          "Воссоздана в 2005 году в память о мечети, разрушенной при взятии Казани Иваном Грозным. " +
                          "Вмещает до 1500 человек, является символом возрождения татарской культуры.",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/2/22/Kul_Sharif_mosque_in_Kazan_Kremlin.jpg/1280px-Kul_Sharif_mosque_in_Kazan_Kremlin.jpg",
                WorkingHours = "9:00–18:00, пятница — выходной для туристов",
                VisitCost = 100
            }
        );
    }
}
