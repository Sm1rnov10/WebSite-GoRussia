using Microsoft.EntityFrameworkCore;
using MyTourSite.Models;

namespace MyTourSite.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Tour> Tours { get; set; }
        public DbSet<Excursion> Excursions { get; set; }
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<HotTour> HotTours { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Excursion>().HasData(
                new Excursion
                {
                    Id = 1,
                    Title = "Обзорная экскурсия по Сочи",
                    Description = "Классический маршрут по главным достопримечательностям города: Морской вокзал, набережная, парк «Ривьера», Зимний театр.",
                    DurationHours = 4,
                    Type = "Автобусно-пешеходная",
                    Languages = "RU, EN",
                    MaxGroupSize = 25,
                    Price = 2500,
                    ImageUrl = "/img/7.jpg",
                    Tags = "Можно с детьми",
                    KidsAllowed = true,
                    Rating = 4.8
                },
                new Excursion
                {
                    Id = 2,
                    Title = "Красная Поляна и Роза Хутор",
                    Description = "Поездка в горы с посещением посёлка Красная Поляна и курорта «Роза Хутор».",
                    DurationHours = 8,
                    Type = "Автобусная",
                    Languages = "RU",
                    MaxGroupSize = 40,
                    Price = 3900,
                    ImageUrl = "/img/8.webp",
                    Tags = "Для всей семьи",
                    KidsAllowed = true,
                    Rating = 4.9
                },
                new Excursion
                {
                    Id = 3,
                    Title = "33 водопада и Форелевое хозяйство",
                    Description = "Живописный маршрут по ущелью реки Шахе: каскад из 33 водопадов.",
                    DurationHours = 6,
                    Type = "Джип-тур",
                    Languages = "RU",
                    MaxGroupSize = 10,
                    Price = 3200,
                    ImageUrl = "/img/9.webp",
                    Tags = "Активный отдых",
                    KidsAllowed = false,
                    Rating = 4.7
                }
            );

            // Начальные данные для отелей
            modelBuilder.Entity<Hotel>().HasData(
                new Hotel
                {
                    Id = 1,
                    Name = "Сочи Парк Отель",
                    Description = "Расположен на закрытой территории с ухоженными зелёными зонами, до моря 500 метров.",
                    Address = "г. Сочи, Сиреневый проезд, 1/6",
                    Rating = 8.9,
                    PriceFrom = 15586,
                    ImageUrl = "/img/7.webp",
                    ComfortLevel = "Комфорт",
                    Tags = "Семейный отель, SPA"
                },
                new Hotel
                {
                    Id = 2,
                    Name = "Отель Lotte",
                    Description = "Пятизвездочный отель в центре Самары, бассейн 150 м², ресторан.",
                    Address = "г. Самара, ул. Самарская, д.110",
                    Rating = 9.1,
                    PriceFrom = 15586,
                    ImageUrl = "/img/6.jpg",
                    ComfortLevel = "Премиум",
                    Tags = "SPA, Ресторан"
                }
            );

            // Номера для отелей
            modelBuilder.Entity<Room>().HasData(
                new Room { Id = 1, HotelId = 1, Type = "Стандартный номер", Description = "Уютный номер с одной большой кроватью.", Area = 18, Capacity = 2, PricePerNight = 3900, ImageUrl = "/img/10.jpg", Features = "Wi-Fi, Кондиционер, Телевизор" },
                new Room { Id = 2, HotelId = 1, Type = "Семейный номер", Description = "Просторный номер с двуспальной кроватью и диваном.", Area = 25, Capacity = 3, PricePerNight = 5200, ImageUrl = "/img/10.webp", Features = "Wi-Fi, Кондиционер, Детская кроватка" },
                new Room { Id = 3, HotelId = 1, Type = "Номер с видом на море", Description = "Комфортный номер с балконом и видом на море.", Area = 22, Capacity = 2, PricePerNight = 6300, ImageUrl = "/img/10.jpeg", Features = "Балкон, Wi-Fi, Кондиционер, Чайный набор" }
            );

            // Горящие туры (5-6 штук)
            modelBuilder.Entity<HotTour>().HasData(
                new HotTour
                {
                    Id = 1,
                    Title = "Новый год в сердце Кёнигсберга",
                    Description = "Вылет через несколько дней. Прогулки по историческому центру, праздничные ярмарки.",
                    Duration = 4,
                    Price = 51900,
                    OldPrice = 58900,
                    ImageUrl = "/img/8.jpg",
                    DepartureDate = new DateTime(2024, 12, 31),
                    RemainingSeats = 8,
                    MetaType = "Экскурсионный тур",
                    KidsAllowed = true,
                    DiscountPercent = 12
                },
                new HotTour
                {
                    Id = 2,
                    Title = "Ледяной Байкал: кристальный лёд и сопки",
                    Description = "Зимний тур на Байкал с катанием по льду, поездкой на Хобой.",
                    Duration = 5,
                    Price = 79000,
                    OldPrice = 89000,
                    ImageUrl = "/img/9.jpg",
                    DepartureDate = new DateTime(2025, 2, 20),
                    RemainingSeats = 2,
                    MetaType = "Активный тур",
                    KidsAllowed = false,
                    DiscountPercent = 11
                }
        
            );
            modelBuilder.Entity<Tour>().HasData(
                new Tour
                {
                    Id = 1,
                    Title = "Новый год в сердце Кёнигсберга",
                    Description = "В зимние праздники Калининград выглядит как город из рождественской открытки.",
                    Price = 51900,
                    Duration = 4,
                    KidsAllowed = true,
                    Accommodation = "Отель",
                    Comfort = "Стандарт",
                    Difficulty = "Легкий",
                    GroupSize = "1–5",
                    Popularity = 1,
                    Date = new DateTime(2024, 12, 31),
                    ImageUrl = "/img/8.jpg",
                    MetaType = "Экскурсионный тур"
                },
                new Tour
                {
                    Id = 2,
                    Title = "Зимний Сочи: море и горы",
                    Description = "Короткий тур: прогулки по старому городу, посещение собора и ярмарки.",
                    Price = 47500,
                    Duration = 3,
                    KidsAllowed = false,
                    Accommodation = "Апартаменты",
                    Comfort = "Комфорт",
                    Difficulty = "Легкий",
                    GroupSize = "6–10",
                    Popularity = 2,
                    Date = new DateTime(2024, 12, 30),
                    ImageUrl = "/img/7.jpg",
                    MetaType = "Экскурсионный тур"
                },
                new Tour
                {
                    Id = 3,
                    Title = "Ледяной Байкал: кристальный лёд и сопки",
                    Description = "Расширенная программа с выездом к Балтийскому морю: Зеленоградск и Куршская коса.",
                    Price = 55000,
                    Duration = 5,
                    KidsAllowed = true,
                    Accommodation = "Кемпинг",
                    Comfort = "Эконом",
                    Difficulty = "Средний",
                    GroupSize = "11–15",
                    Popularity = 3,
                    Date = new DateTime(2025, 1, 2),
                    ImageUrl = "/img/9.jpg",
                    MetaType = "Экскурсионный тур"
                },
                new Tour
                {
                    Id = 4,
                    Title = "Алтай: Золотые горы и шаманские легенды",
                    Description = "Незабываемое путешествие к горным озерам и перевалам Алтая.",
                    Price = 78000,
                    Duration = 8,
                    KidsAllowed = false,
                    Accommodation = "Хостел",
                    Comfort = "Эконом",
                    Difficulty = "Сложный",
                    GroupSize = "16+",
                    Popularity = 4,
                    Date = new DateTime(2025, 1, 15),
                    ImageUrl = "/img/алтай.webp",
                    MetaType = "Активный тур"
                },
                new Tour
                {
                    Id = 5,
                    Title = "Карелия: Скандинавская сказка",
                    Description = "Водопады, мраморные каньоны и настоящая северная природа.",
                    Price = 62000,
                    Duration = 6,
                    KidsAllowed = true,
                    Accommodation = "Отель",
                    Comfort = "Премиум",
                    Difficulty = "Средний",
                    GroupSize = "6–10",
                    Popularity = 5,
                    Date = new DateTime(2025, 1, 10),
                    ImageUrl = "/img/карелия.webp",
                    MetaType = "Комбинированный тур"
                },
                new Tour
                {
                    Id = 6,
                    Title = "Гранд-тур по Золотому кольцу",
                    Description = "Древние города России: Суздаль, Владимир, Ярославль.",
                    Price = 45000,
                    Duration = 5,
                    KidsAllowed = true,
                    Accommodation = "Отель",
                    Comfort = "Стандарт",
                    Difficulty = "Легкий",
                    GroupSize = "6–10",
                    Popularity = 6,
                    Date = new DateTime(2025, 2, 5),
                    ImageUrl = "/img/11.jpg",
                    MetaType = "Экскурсионный тур"
                },
                new Tour
                {
                    Id = 7,
                    Title = "Выходные на Кавказе: Домбай",
                    Description = "Горные пейзажи, канатные дороги и национальная кухня.",
                    Price = 35000,
                    Duration = 3,
                    KidsAllowed = true,
                    Accommodation = "Кемпинг",
                    Comfort = "Эконом",
                    Difficulty = "Средний",
                    GroupSize = "11–15",
                    Popularity = 7,
                    Date = new DateTime(2025, 2, 20),
                    ImageUrl = "/img/кавказ.webp",
                    MetaType = "Активный тур"
                },
                new Tour
                {
                    Id = 8,
                    Title = "Путешествие на Камчатку",
                    Description = "Вулканы, гейзеры и дикая природа полуострова.",
                    Price = 120000,
                    Duration = 10,
                    KidsAllowed = false,
                    Accommodation = "Хостел",
                    Comfort = "Комфорт",
                    Difficulty = "Сложный",
                    GroupSize = "1–5",
                    Popularity = 8,
                    Date = new DateTime(2025, 3, 1),
                    ImageUrl = "/img/12.jpg",
                    MetaType = "Экстремальный тур"
                },
                new Tour
                {
                    Id = 9,
                    Title = "Санкт-Петербург: северная Венеция",
                    Description = "Разводные мосты, Эрмитаж и уютные каналы.",
                    Price = 28000,
                    Duration = 3,
                    KidsAllowed = true,
                    Accommodation = "Апартаменты",
                    Comfort = "Премиум",
                    Difficulty = "Легкий",
                    GroupSize = "1–5",
                    Popularity = 9,
                    Date = new DateTime(2025, 3, 15),
                    ImageUrl = "/img/1.jfif",
                    MetaType = "Экскурсионный тур"
                },
                new Tour
                {
                    Id = 10,
                    Title = "Тур в Мурманск: охота за северным сиянием",
                    Description = "Териберка, океан и шанс увидеть Аврору.",
                    Price = 49000,
                    Duration = 4,
                    KidsAllowed = false,
                    Accommodation = "Отель",
                    Comfort = "Стандарт",
                    Difficulty = "Средний",
                    GroupSize = "6–10",
                    Popularity = 10,
                    Date = new DateTime(2025, 3, 5),
                    ImageUrl = "/img/2.jfif",
                    MetaType = "Экскурсионный тур"
                }
            );
        }
    }
}