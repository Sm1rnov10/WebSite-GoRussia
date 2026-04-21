IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Tours] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(200) NOT NULL,
    [Description] nvarchar(500) NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [Duration] int NOT NULL,
    [KidsAllowed] bit NOT NULL,
    [Accommodation] nvarchar(50) NOT NULL,
    [Comfort] nvarchar(50) NOT NULL,
    [Difficulty] nvarchar(50) NOT NULL,
    [GroupSize] nvarchar(50) NOT NULL,
    [Popularity] int NOT NULL,
    [Date] datetime2 NOT NULL,
    [ImageUrl] nvarchar(200) NOT NULL,
    [MetaType] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_Tours] PRIMARY KEY ([Id])
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Accommodation', N'Comfort', N'Date', N'Description', N'Difficulty', N'Duration', N'GroupSize', N'ImageUrl', N'KidsAllowed', N'MetaType', N'Popularity', N'Price', N'Title') AND [object_id] = OBJECT_ID(N'[Tours]'))
    SET IDENTITY_INSERT [Tours] ON;
INSERT INTO [Tours] ([Id], [Accommodation], [Comfort], [Date], [Description], [Difficulty], [Duration], [GroupSize], [ImageUrl], [KidsAllowed], [MetaType], [Popularity], [Price], [Title])
VALUES (1, N'Отель', N'Стандарт', '2024-12-31T00:00:00.0000000', N'В зимние праздники Калининград выглядит как город из рождественской открытки.', N'Легкий', 4, N'1–5', N'/img/8.jpg', CAST(1 AS bit), N'Экскурсионный тур', 1, 51900.0, N'Новый год в сердце Кёнигсберга'),
(2, N'Апартаменты', N'Комфорт', '2024-12-30T00:00:00.0000000', N'Короткий тур: прогулки по старому городу, посещение собора и ярмарки.', N'Легкий', 3, N'6–10', N'/img/7.jpg', CAST(0 AS bit), N'Экскурсионный тур', 2, 47500.0, N'Зимний Сочи: море и горы'),
(3, N'Кемпинг', N'Эконом', '2025-01-02T00:00:00.0000000', N'Расширенная программа с выездом к Балтийскому морю: Зеленоградск и Куршская коса.', N'Средний', 5, N'11–15', N'/img/9.jpg', CAST(1 AS bit), N'Экскурсионный тур', 3, 55000.0, N'Ледяной Байкал: кристальный лёд и сопки'),
(4, N'Хостел', N'Эконом', '2025-01-15T00:00:00.0000000', N'Незабываемое путешествие к горным озерам и перевалам Алтая.', N'Сложный', 8, N'16+', N'/img/алтай.webp', CAST(0 AS bit), N'Активный тур', 4, 78000.0, N'Алтай: Золотые горы и шаманские легенды'),
(5, N'Отель', N'Премиум', '2025-01-10T00:00:00.0000000', N'Водопады, мраморные каньоны и настоящая северная природа.', N'Средний', 6, N'6–10', N'/img/карелия.webp', CAST(1 AS bit), N'Комбинированный тур', 5, 62000.0, N'Карелия: Скандинавская сказка'),
(6, N'Отель', N'Стандарт', '2025-02-05T00:00:00.0000000', N'Древние города России: Суздаль, Владимир, Ярославль.', N'Легкий', 5, N'6–10', N'/img/golden-ring.jpg', CAST(1 AS bit), N'Экскурсионный тур', 6, 45000.0, N'Гранд-тур по Золотому кольцу'),
(7, N'Кемпинг', N'Эконом', '2025-02-20T00:00:00.0000000', N'Горные пейзажи, канатные дороги и национальная кухня.', N'Средний', 3, N'11–15', N'/img/dombay.jpg', CAST(1 AS bit), N'Активный тур', 7, 35000.0, N'Выходные на Кавказе: Домбай'),
(8, N'Хостел', N'Комфорт', '2025-03-01T00:00:00.0000000', N'Вулканы, гейзеры и дикая природа полуострова.', N'Сложный', 10, N'1–5', N'/img/kamchatka.jpg', CAST(0 AS bit), N'Экстремальный тур', 8, 120000.0, N'Путешествие на Камчатку'),
(9, N'Апартаменты', N'Премиум', '2025-03-15T00:00:00.0000000', N'Разводные мосты, Эрмитаж и уютные каналы.', N'Легкий', 3, N'1–5', N'/img/spb.jpg', CAST(1 AS bit), N'Экскурсионный тур', 9, 28000.0, N'Санкт-Петербург: северная Венеция'),
(10, N'Отель', N'Стандарт', '2025-03-05T00:00:00.0000000', N'Териберка, океан и шанс увидеть Аврору.', N'Средний', 4, N'6–10', N'/img/murmansk.jpg', CAST(0 AS bit), N'Экскурсионный тур', 10, 49000.0, N'Тур в Мурманск: охота за северным сиянием');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Accommodation', N'Comfort', N'Date', N'Description', N'Difficulty', N'Duration', N'GroupSize', N'ImageUrl', N'KidsAllowed', N'MetaType', N'Popularity', N'Price', N'Title') AND [object_id] = OBJECT_ID(N'[Tours]'))
    SET IDENTITY_INSERT [Tours] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260329085431_InitialCreate', N'9.0.4');

UPDATE [Tours] SET [ImageUrl] = N'/img/11.jpg'
WHERE [Id] = 6;
SELECT @@ROWCOUNT;


UPDATE [Tours] SET [ImageUrl] = N'/img/кавказ.wepb'
WHERE [Id] = 7;
SELECT @@ROWCOUNT;


UPDATE [Tours] SET [ImageUrl] = N'/img/12.jpg'
WHERE [Id] = 8;
SELECT @@ROWCOUNT;


UPDATE [Tours] SET [ImageUrl] = N'/img/1.jfif'
WHERE [Id] = 9;
SELECT @@ROWCOUNT;


UPDATE [Tours] SET [ImageUrl] = N'/img/2.jfif'
WHERE [Id] = 10;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260329091914_UpdateImagePaths', N'9.0.4');

CREATE TABLE [Bookings] (
    [Id] int NOT NULL IDENTITY,
    [EntityType] nvarchar(max) NOT NULL,
    [EntityId] int NOT NULL,
    [GuestName] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [CheckInDate] datetime2 NULL,
    [CheckOutDate] datetime2 NULL,
    [Adults] int NOT NULL,
    [Children] int NOT NULL,
    [Nights] int NOT NULL,
    [TotalPrice] decimal(18,2) NOT NULL,
    [Comment] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Bookings] PRIMARY KEY ([Id])
);

CREATE TABLE [Excursions] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(200) NOT NULL,
    [Description] nvarchar(1000) NOT NULL,
    [DurationHours] int NOT NULL,
    [Type] nvarchar(50) NOT NULL,
    [Languages] nvarchar(50) NOT NULL,
    [MaxGroupSize] int NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [ImageUrl] nvarchar(200) NOT NULL,
    [Tags] nvarchar(100) NOT NULL,
    [KidsAllowed] bit NOT NULL,
    [Rating] float NOT NULL,
    CONSTRAINT [PK_Excursions] PRIMARY KEY ([Id])
);

CREATE TABLE [Hotels] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [Rating] float NOT NULL,
    [PriceFrom] decimal(18,2) NOT NULL,
    [ImageUrl] nvarchar(max) NOT NULL,
    [ComfortLevel] nvarchar(max) NOT NULL,
    [Tags] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Hotels] PRIMARY KEY ([Id])
);

CREATE TABLE [HotTours] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Duration] int NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [OldPrice] decimal(18,2) NOT NULL,
    [ImageUrl] nvarchar(max) NOT NULL,
    [DepartureDate] datetime2 NOT NULL,
    [RemainingSeats] int NOT NULL,
    [MetaType] nvarchar(max) NOT NULL,
    [KidsAllowed] bit NOT NULL,
    [DiscountPercent] int NOT NULL,
    CONSTRAINT [PK_HotTours] PRIMARY KEY ([Id])
);

CREATE TABLE [Rooms] (
    [Id] int NOT NULL IDENTITY,
    [HotelId] int NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Area] int NOT NULL,
    [Capacity] int NOT NULL,
    [PricePerNight] decimal(18,2) NOT NULL,
    [ImageUrl] nvarchar(max) NOT NULL,
    [Features] nvarchar(max) NOT NULL,
    [IsAvailable] bit NOT NULL,
    CONSTRAINT [PK_Rooms] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Rooms_Hotels_HotelId] FOREIGN KEY ([HotelId]) REFERENCES [Hotels] ([Id]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'DurationHours', N'ImageUrl', N'KidsAllowed', N'Languages', N'MaxGroupSize', N'Price', N'Rating', N'Tags', N'Title', N'Type') AND [object_id] = OBJECT_ID(N'[Excursions]'))
    SET IDENTITY_INSERT [Excursions] ON;
INSERT INTO [Excursions] ([Id], [Description], [DurationHours], [ImageUrl], [KidsAllowed], [Languages], [MaxGroupSize], [Price], [Rating], [Tags], [Title], [Type])
VALUES (1, N'Классический маршрут по главным достопримечательностям города: Морской вокзал, набережная, парк «Ривьера», Зимний театр.', 4, N'/img/7.jpg', CAST(1 AS bit), N'RU, EN', 25, 2500.0, 4.7999999999999998E0, N'Можно с детьми', N'Обзорная экскурсия по Сочи', N'Автобусно-пешеходная'),
(2, N'Поездка в горы с посещением посёлка Красная Поляна и курорта «Роза Хутор».', 8, N'/img/8.webp', CAST(1 AS bit), N'RU', 40, 3900.0, 4.9000000000000004E0, N'Для всей семьи', N'Красная Поляна и Роза Хутор', N'Автобусная'),
(3, N'Живописный маршрут по ущелью реки Шахе: каскад из 33 водопадов.', 6, N'/img/9.webp', CAST(0 AS bit), N'RU', 10, 3200.0, 4.7000000000000002E0, N'Активный отдых', N'33 водопада и Форелевое хозяйство', N'Джип-тур');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'DurationHours', N'ImageUrl', N'KidsAllowed', N'Languages', N'MaxGroupSize', N'Price', N'Rating', N'Tags', N'Title', N'Type') AND [object_id] = OBJECT_ID(N'[Excursions]'))
    SET IDENTITY_INSERT [Excursions] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DepartureDate', N'Description', N'DiscountPercent', N'Duration', N'ImageUrl', N'KidsAllowed', N'MetaType', N'OldPrice', N'Price', N'RemainingSeats', N'Title') AND [object_id] = OBJECT_ID(N'[HotTours]'))
    SET IDENTITY_INSERT [HotTours] ON;
INSERT INTO [HotTours] ([Id], [DepartureDate], [Description], [DiscountPercent], [Duration], [ImageUrl], [KidsAllowed], [MetaType], [OldPrice], [Price], [RemainingSeats], [Title])
VALUES (1, '2024-12-31T00:00:00.0000000', N'Вылет через несколько дней. Прогулки по историческому центру, праздничные ярмарки.', 12, 4, N'/img/8.jpg', CAST(1 AS bit), N'Экскурсионный тур', 58900.0, 51900.0, 8, N'Новый год в сердце Кёнигсберга'),
(2, '2025-02-20T00:00:00.0000000', N'Зимний тур на Байкал с катанием по льду, поездкой на Хобой.', 11, 5, N'/img/9.jpg', CAST(0 AS bit), N'Активный тур', 89000.0, 79000.0, 2, N'Ледяной Байкал: кристальный лёд и сопки');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DepartureDate', N'Description', N'DiscountPercent', N'Duration', N'ImageUrl', N'KidsAllowed', N'MetaType', N'OldPrice', N'Price', N'RemainingSeats', N'Title') AND [object_id] = OBJECT_ID(N'[HotTours]'))
    SET IDENTITY_INSERT [HotTours] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Address', N'ComfortLevel', N'Description', N'ImageUrl', N'Name', N'PriceFrom', N'Rating', N'Tags') AND [object_id] = OBJECT_ID(N'[Hotels]'))
    SET IDENTITY_INSERT [Hotels] ON;
INSERT INTO [Hotels] ([Id], [Address], [ComfortLevel], [Description], [ImageUrl], [Name], [PriceFrom], [Rating], [Tags])
VALUES (1, N'г. Сочи, Сиреневый проезд, 1/6', N'Комфорт', N'Расположен на закрытой территории с ухоженными зелёными зонами, до моря 500 метров.', N'/img/7.webp', N'Сочи Парк Отель', 15586.0, 8.9000000000000004E0, N'Семейный отель, SPA'),
(2, N'г. Самара, ул. Самарская, д.110', N'Премиум', N'Пятизвездочный отель в центре Самары, бассейн 150 м², ресторан.', N'/img/6.jpg', N'Отель Lotte', 15586.0, 9.0999999999999996E0, N'SPA, Ресторан');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Address', N'ComfortLevel', N'Description', N'ImageUrl', N'Name', N'PriceFrom', N'Rating', N'Tags') AND [object_id] = OBJECT_ID(N'[Hotels]'))
    SET IDENTITY_INSERT [Hotels] OFF;

UPDATE [Tours] SET [ImageUrl] = N'/img/кавказ.webp'
WHERE [Id] = 7;
SELECT @@ROWCOUNT;


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Area', N'Capacity', N'Description', N'Features', N'HotelId', N'ImageUrl', N'IsAvailable', N'PricePerNight', N'Type') AND [object_id] = OBJECT_ID(N'[Rooms]'))
    SET IDENTITY_INSERT [Rooms] ON;
INSERT INTO [Rooms] ([Id], [Area], [Capacity], [Description], [Features], [HotelId], [ImageUrl], [IsAvailable], [PricePerNight], [Type])
VALUES (1, 18, 2, N'Уютный номер с одной большой кроватью.', N'Wi-Fi, Кондиционер, Телевизор', 1, N'/img/10.jpg', CAST(1 AS bit), 3900.0, N'Стандартный номер'),
(2, 25, 3, N'Просторный номер с двуспальной кроватью и диваном.', N'Wi-Fi, Кондиционер, Детская кроватка', 1, N'/img/10.webp', CAST(1 AS bit), 5200.0, N'Семейный номер'),
(3, 22, 2, N'Комфортный номер с балконом и видом на море.', N'Балкон, Wi-Fi, Кондиционер, Чайный набор', 1, N'/img/10.jpeg', CAST(1 AS bit), 6300.0, N'Номер с видом на море');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Area', N'Capacity', N'Description', N'Features', N'HotelId', N'ImageUrl', N'IsAvailable', N'PricePerNight', N'Type') AND [object_id] = OBJECT_ID(N'[Rooms]'))
    SET IDENTITY_INSERT [Rooms] OFF;

CREATE INDEX [IX_Rooms_HotelId] ON [Rooms] ([HotelId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260329095039_AddExcursionsHotelsRoomsHotToursBookings', N'9.0.4');

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260329100112_AddAllEntities', N'9.0.4');

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260329105126_AddBookingsTable', N'9.0.4');

COMMIT;
GO

