using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyTourSite.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tours",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    KidsAllowed = table.Column<bool>(type: "bit", nullable: false),
                    Accommodation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Comfort = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Difficulty = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GroupSize = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Popularity = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MetaType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tours", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Tours",
                columns: new[] { "Id", "Accommodation", "Comfort", "Date", "Description", "Difficulty", "Duration", "GroupSize", "ImageUrl", "KidsAllowed", "MetaType", "Popularity", "Price", "Title" },
                values: new object[,]
                {
                    { 1, "Отель", "Стандарт", new DateTime(2024, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "В зимние праздники Калининград выглядит как город из рождественской открытки.", "Легкий", 4, "1–5", "/img/8.jpg", true, "Экскурсионный тур", 1, 51900m, "Новый год в сердце Кёнигсберга" },
                    { 2, "Апартаменты", "Комфорт", new DateTime(2024, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Короткий тур: прогулки по старому городу, посещение собора и ярмарки.", "Легкий", 3, "6–10", "/img/7.jpg", false, "Экскурсионный тур", 2, 47500m, "Зимний Сочи: море и горы" },
                    { 3, "Кемпинг", "Эконом", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Расширенная программа с выездом к Балтийскому морю: Зеленоградск и Куршская коса.", "Средний", 5, "11–15", "/img/9.jpg", true, "Экскурсионный тур", 3, 55000m, "Ледяной Байкал: кристальный лёд и сопки" },
                    { 4, "Хостел", "Эконом", new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Незабываемое путешествие к горным озерам и перевалам Алтая.", "Сложный", 8, "16+", "/img/алтай.webp", false, "Активный тур", 4, 78000m, "Алтай: Золотые горы и шаманские легенды" },
                    { 5, "Отель", "Премиум", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Водопады, мраморные каньоны и настоящая северная природа.", "Средний", 6, "6–10", "/img/карелия.webp", true, "Комбинированный тур", 5, 62000m, "Карелия: Скандинавская сказка" },
                    { 6, "Отель", "Стандарт", new DateTime(2025, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Древние города России: Суздаль, Владимир, Ярославль.", "Легкий", 5, "6–10", "/img/golden-ring.jpg", true, "Экскурсионный тур", 6, 45000m, "Гранд-тур по Золотому кольцу" },
                    { 7, "Кемпинг", "Эконом", new DateTime(2025, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Горные пейзажи, канатные дороги и национальная кухня.", "Средний", 3, "11–15", "/img/dombay.jpg", true, "Активный тур", 7, 35000m, "Выходные на Кавказе: Домбай" },
                    { 8, "Хостел", "Комфорт", new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Вулканы, гейзеры и дикая природа полуострова.", "Сложный", 10, "1–5", "/img/kamchatka.jpg", false, "Экстремальный тур", 8, 120000m, "Путешествие на Камчатку" },
                    { 9, "Апартаменты", "Премиум", new DateTime(2025, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Разводные мосты, Эрмитаж и уютные каналы.", "Легкий", 3, "1–5", "/img/spb.jpg", true, "Экскурсионный тур", 9, 28000m, "Санкт-Петербург: северная Венеция" },
                    { 10, "Отель", "Стандарт", new DateTime(2025, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Териберка, океан и шанс увидеть Аврору.", "Средний", 4, "6–10", "/img/murmansk.jpg", false, "Экскурсионный тур", 10, 49000m, "Тур в Мурманск: охота за северным сиянием" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tours");
        }
    }
}
