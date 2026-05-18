using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TouristGuide.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Region = table.Column<string>(type: "TEXT", nullable: false),
                    Population = table.Column<int>(type: "INTEGER", nullable: false),
                    History = table.Column<string>(type: "TEXT", nullable: false),
                    CoatOfArmsUrl = table.Column<string>(type: "TEXT", nullable: true),
                    PhotoUrl = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Attractions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    CityId = table.Column<int>(type: "INTEGER", nullable: false),
                    History = table.Column<string>(type: "TEXT", nullable: false),
                    PhotoUrl = table.Column<string>(type: "TEXT", nullable: true),
                    WorkingHours = table.Column<string>(type: "TEXT", nullable: true),
                    VisitCost = table.Column<decimal>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attractions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attractions_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "Id", "CoatOfArmsUrl", "History", "Name", "PhotoUrl", "Population", "Region" },
                values: new object[,]
                {
                    { 1, "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6a/Coat_of_Arms_of_Moscow.svg/240px-Coat_of_Arms_of_Moscow.svg.png", "Москва — столица России, основана в 1147 году князем Юрием Долгоруким. На протяжении веков город был центром русской государственности, культуры и православия. В 1812 году пережила нашествие Наполеона, была сожжена и восстановлена. В советское время стала столицей СССР и крупнейшим промышленным центром страны.", "Москва", "https://upload.wikimedia.org/wikipedia/commons/thumb/c/c4/GUM_After_Rain.jpg/1280px-GUM_After_Rain.jpg", 12655000, "Центральный федеральный округ" },
                    { 2, "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9e/Coat_of_Arms_of_Saint_Petersburg_%282003%29.svg/240px-Coat_of_Arms_of_Saint_Petersburg_%282003%29.svg.png", "Санкт-Петербург основан Петром I в 1703 году на берегах Невы. До 1918 года — столица Российской империи. Во время Второй мировой войны выдержал 872-дневную блокаду. Город известен как культурная столица России с богатейшим архитектурным наследием.", "Санкт-Петербург", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/52/Hermitage_museum_2007.jpg/1280px-Hermitage_museum_2007.jpg", 5601000, "Северо-Западный федеральный округ" },
                    { 3, "https://upload.wikimedia.org/wikipedia/commons/thumb/1/10/Coat_of_arms_of_Kazan.svg/240px-Coat_of_arms_of_Kazan.svg.png", "Казань — столица Республики Татарстан, один из крупнейших городов России. Основана в X веке, была столицей Казанского ханства. В 1552 году присоединена к Русскому царству Иваном Грозным. Уникальное сочетание русской и татарской культур делает город особенным.", "Казань", "https://upload.wikimedia.org/wikipedia/commons/thumb/4/47/Kazan_Kremlin_from_Kazanka_river_2.jpg/1280px-Kazan_Kremlin_from_Kazanka_river_2.jpg", 1257000, "Приволжский федеральный округ" }
                });

            migrationBuilder.InsertData(
                table: "Attractions",
                columns: new[] { "Id", "CityId", "History", "Name", "PhotoUrl", "VisitCost", "WorkingHours" },
                values: new object[,]
                {
                    { 1, 1, "Красная площадь — главная площадь Москвы, сформировалась в конце XV века при Иване III. Исторически место народных собраний, торговли и государственных церемоний. Включена в список объектов Всемирного наследия ЮНЕСКО в 1990 году.", "Красная площадь", "https://upload.wikimedia.org/wikipedia/commons/thumb/8/85/Red_Square%2C_Moscow.jpg/1280px-Red_Square%2C_Moscow.jpg", null, "Круглосуточно" },
                    { 2, 1, "Кремль — древнейшая часть Москвы, официальная резиденция Президента России. Первые укрепления появились в 1156 году. Современные кирпичные стены возведены в 1485–1495 годах. На территории — соборы, дворцы, музеи и колокольня Ивана Великого.", "Московский Кремль", "https://upload.wikimedia.org/wikipedia/commons/thumb/d/d7/Vodovzvodnaya_Tower_of_Moscow_Kremlin_%28color-corrected%29.jpg/800px-Vodovzvodnaya_Tower_of_Moscow_Kremlin_%28color-corrected%29.jpg", 700m, "10:00–17:00, выходной — четверг" },
                    { 3, 2, "Эрмитаж — один из крупнейших и наиболее значительных художественных и культурно-исторических музеев мира. Основан в 1764 году императрицей Екатериной II. Коллекция насчитывает более трёх миллионов экспонатов.", "Государственный Эрмитаж", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/52/Hermitage_museum_2007.jpg/1280px-Hermitage_museum_2007.jpg", 500m, "10:30–18:00, пятница и суббота до 21:00, выходной — понедельник" },
                    { 4, 2, "Петергоф — дворцово-парковый ансамбль на южном берегу Финского залива. Заложен Петром I в начале XVIII века. Знаменит уникальной системой фонтанов, работающей без насосов благодаря перепаду высот.", "Петергоф", "https://upload.wikimedia.org/wikipedia/commons/thumb/2/28/Peterhof_Grand_Cascade_2.jpg/1280px-Peterhof_Grand_Cascade_2.jpg", 600m, "9:00–20:00 (парки), дворец 10:30–18:00" },
                    { 5, 3, "Казанский Кремль — единственный в мире образец татарского зодчества XVI века. Построен после завоевания Казани в 1552 году на месте прежней татарской крепости. Объект Всемирного наследия ЮНЕСКО с 2000 года. На территории — мечеть Кул-Шариф и Благовещенский собор.", "Казанский Кремль", "https://upload.wikimedia.org/wikipedia/commons/thumb/4/47/Kazan_Kremlin_from_Kazanka_river_2.jpg/1280px-Kazan_Kremlin_from_Kazanka_river_2.jpg", null, "8:00–20:00" },
                    { 6, 3, "Мечеть Кул-Шариф — главная джума-мечеть Татарстана, расположена на территории Казанского Кремля. Воссоздана в 2005 году в память о мечети, разрушенной при взятии Казани Иваном Грозным. Вмещает до 1500 человек, является символом возрождения татарской культуры.", "Мечеть Кул-Шариф", "https://upload.wikimedia.org/wikipedia/commons/thumb/2/22/Kul_Sharif_mosque_in_Kazan_Kremlin.jpg/1280px-Kul_Sharif_mosque_in_Kazan_Kremlin.jpg", 100m, "9:00–18:00, пятница — выходной для туристов" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attractions_CityId",
                table: "Attractions",
                column: "CityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attractions");

            migrationBuilder.DropTable(
                name: "Cities");
        }
    }
}
