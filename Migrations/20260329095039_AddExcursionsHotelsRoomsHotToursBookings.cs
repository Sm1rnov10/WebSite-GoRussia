using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyTourSite.Migrations
{
    /// <inheritdoc />
    public partial class AddExcursionsHotelsRoomsHotToursBookings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EntityId = table.Column<int>(type: "int", nullable: false),
                    GuestName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckOutDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Adults = table.Column<int>(type: "int", nullable: false),
                    Children = table.Column<int>(type: "int", nullable: false),
                    Nights = table.Column<int>(type: "int", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Excursions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    DurationHours = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Languages = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MaxGroupSize = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Tags = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    KidsAllowed = table.Column<bool>(type: "bit", nullable: false),
                    Rating = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Excursions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hotels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rating = table.Column<double>(type: "float", nullable: false),
                    PriceFrom = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ComfortLevel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tags = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hotels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HotTours",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OldPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartureDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RemainingSeats = table.Column<int>(type: "int", nullable: false),
                    MetaType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KidsAllowed = table.Column<bool>(type: "bit", nullable: false),
                    DiscountPercent = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HotTours", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HotelId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Area = table.Column<int>(type: "int", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    PricePerNight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Features = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rooms_Hotels_HotelId",
                        column: x => x.HotelId,
                        principalTable: "Hotels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Excursions",
                columns: new[] { "Id", "Description", "DurationHours", "ImageUrl", "KidsAllowed", "Languages", "MaxGroupSize", "Price", "Rating", "Tags", "Title", "Type" },
                values: new object[,]
                {
                    { 1, "Классический маршрут по главным достопримечательностям города: Морской вокзал, набережная, парк «Ривьера», Зимний театр.", 4, "/img/7.jpg", true, "RU, EN", 25, 2500m, 4.7999999999999998, "Можно с детьми", "Обзорная экскурсия по Сочи", "Автобусно-пешеходная" },
                    { 2, "Поездка в горы с посещением посёлка Красная Поляна и курорта «Роза Хутор».", 8, "/img/8.webp", true, "RU", 40, 3900m, 4.9000000000000004, "Для всей семьи", "Красная Поляна и Роза Хутор", "Автобусная" },
                    { 3, "Живописный маршрут по ущелью реки Шахе: каскад из 33 водопадов.", 6, "/img/9.webp", false, "RU", 10, 3200m, 4.7000000000000002, "Активный отдых", "33 водопада и Форелевое хозяйство", "Джип-тур" }
                });

            migrationBuilder.InsertData(
                table: "HotTours",
                columns: new[] { "Id", "DepartureDate", "Description", "DiscountPercent", "Duration", "ImageUrl", "KidsAllowed", "MetaType", "OldPrice", "Price", "RemainingSeats", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Вылет через несколько дней. Прогулки по историческому центру, праздничные ярмарки.", 12, 4, "/img/8.jpg", true, "Экскурсионный тур", 58900m, 51900m, 8, "Новый год в сердце Кёнигсберга" },
                    { 2, new DateTime(2025, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Зимний тур на Байкал с катанием по льду, поездкой на Хобой.", 11, 5, "/img/9.jpg", false, "Активный тур", 89000m, 79000m, 2, "Ледяной Байкал: кристальный лёд и сопки" }
                });

            migrationBuilder.InsertData(
                table: "Hotels",
                columns: new[] { "Id", "Address", "ComfortLevel", "Description", "ImageUrl", "Name", "PriceFrom", "Rating", "Tags" },
                values: new object[,]
                {
                    { 1, "г. Сочи, Сиреневый проезд, 1/6", "Комфорт", "Расположен на закрытой территории с ухоженными зелёными зонами, до моря 500 метров.", "/img/7.webp", "Сочи Парк Отель", 15586m, 8.9000000000000004, "Семейный отель, SPA" },
                    { 2, "г. Самара, ул. Самарская, д.110", "Премиум", "Пятизвездочный отель в центре Самары, бассейн 150 м², ресторан.", "/img/6.jpg", "Отель Lotte", 15586m, 9.0999999999999996, "SPA, Ресторан" }
                });

            migrationBuilder.UpdateData(
                table: "Tours",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImageUrl",
                value: "/img/кавказ.webp");

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Area", "Capacity", "Description", "Features", "HotelId", "ImageUrl", "IsAvailable", "PricePerNight", "Type" },
                values: new object[,]
                {
                    { 1, 18, 2, "Уютный номер с одной большой кроватью.", "Wi-Fi, Кондиционер, Телевизор", 1, "/img/10.jpg", true, 3900m, "Стандартный номер" },
                    { 2, 25, 3, "Просторный номер с двуспальной кроватью и диваном.", "Wi-Fi, Кондиционер, Детская кроватка", 1, "/img/10.webp", true, 5200m, "Семейный номер" },
                    { 3, 22, 2, "Комфортный номер с балконом и видом на море.", "Балкон, Wi-Fi, Кондиционер, Чайный набор", 1, "/img/10.jpeg", true, 6300m, "Номер с видом на море" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_HotelId",
                table: "Rooms",
                column: "HotelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Excursions");

            migrationBuilder.DropTable(
                name: "HotTours");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "Hotels");

            migrationBuilder.UpdateData(
                table: "Tours",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImageUrl",
                value: "/img/кавказ.wepb");
        }
    }
}
