USE master;
GO
IF DB_ID(N'Pixel') IS NOT NULL
BEGIN
    ALTER DATABASE Pixel SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE Pixel;
END
GO
CREATE DATABASE Pixel;
GO
USE Pixel;
GO

CREATE TABLE Exporters (
    id INT NOT NULL PRIMARY KEY,
    name NVARCHAR(255) NOT NULL
);

CREATE TABLE Manufacturers (
    id INT NOT NULL PRIMARY KEY,
    name NVARCHAR(255) NOT NULL
);

CREATE TABLE Users (
    id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    full_name NVARCHAR(255) NOT NULL,
    role NVARCHAR(255) NOT NULL CHECK (role IN (N'Клиент', N'Менеджер', N'Администратор')),
    login NVARCHAR(255) NOT NULL UNIQUE,
    password NVARCHAR(255) NOT NULL
);

CREATE TABLE Order_give_points (
    id INT NOT NULL PRIMARY KEY,
    address NVARCHAR(255) NOT NULL
);

CREATE TABLE Products (
    id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    articule NVARCHAR(255) NOT NULL UNIQUE,
    name NVARCHAR(512) NOT NULL,
    category NVARCHAR(255) NOT NULL CHECK (category IN (N'Клавиатуры', N'Мыши', N'Гарнитуры', N'Веб-камеры', N'Коврики', N'USB-концентраторы')),
    description NVARCHAR(2048) NOT NULL,
    manufacturer_id INT NOT NULL REFERENCES Manufacturers(id),
    exporter_id INT NOT NULL REFERENCES Exporters(id),
    price DECIMAL(10,2) NOT NULL CHECK (price >= 0),
    measurement NVARCHAR(16) NOT NULL DEFAULT N'шт.',
    quantity INT NOT NULL DEFAULT 0 CHECK (quantity >= 0),
    discount DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (discount >= 0 AND discount <= 100),
    image_url NVARCHAR(255) NULL
);

CREATE TABLE Orders (
    id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    articule NVARCHAR(255) NOT NULL UNIQUE,
    status NVARCHAR(255) NOT NULL CHECK (status IN (N'Новый', N'В обработке', N'Готов к выдаче', N'Выдан', N'Отменен')),
    order_give_point_id INT NOT NULL REFERENCES Order_give_points(id),
    created_at DATE NOT NULL,
    give_date DATE NULL,
    CHECK (give_date IS NULL OR give_date >= created_at)
);

CREATE TABLE Order_items (
    order_articule NVARCHAR(255) NOT NULL REFERENCES Orders(articule),
    product_articule NVARCHAR(255) NOT NULL REFERENCES Products(articule),
    quantity INT NOT NULL CHECK (quantity > 0),
    PRIMARY KEY (order_articule, product_articule)
);
GO

INSERT INTO Exporters (id, name) VALUES
    (1, N'ООО «ТехноСклад»'),
    (2, N'ООО «Вектор Поставка»'),
    (3, N'АО «Цифровой опт»'),
    (4, N'ООО «Периферия Плюс»');

INSERT INTO Manufacturers (id, name) VALUES
    (1, N'KeyForge'),
    (2, N'Orbit Devices'),
    (3, N'Nova Gear'),
    (4, N'Pulse Tech'),
    (5, N'Vector Lab');

INSERT INTO Order_give_points (id, address) VALUES
    (1, N'г. Учебный, ул. Центральная, 12'),
    (2, N'г. Учебный, ул. Лесная, 8'),
    (3, N'г. Учебный, пр. Мира, 31'),
    (4, N'г. Учебный, ул. Садовая, 5');

INSERT INTO Users (full_name, role, login, password) VALUES
    (N'Смирнова Анна Олеговна', N'Администратор', N'px_admin1', N'Test3-01!'),
    (N'Кузнецов Павел Игоревич', N'Администратор', N'px_admin2', N'Test3-02!'),
    (N'Орлова Мария Сергеевна', N'Менеджер', N'px_manager3', N'Test3-03!'),
    (N'Волков Дмитрий Андреевич', N'Менеджер', N'px_manager4', N'Test3-04!'),
    (N'Морозова Елена Викторовна', N'Менеджер', N'px_manager5', N'Test3-05!'),
    (N'Соколов Артем Денисович', N'Клиент', N'px_client6', N'Test3-06!'),
    (N'Лебедева Ирина Максимовна', N'Клиент', N'px_client7', N'Test3-07!'),
    (N'Новиков Роман Алексеевич', N'Клиент', N'px_client8', N'Test3-08!'),
    (N'Федорова Ольга Ивановна', N'Клиент', N'px_client9', N'Test3-09!'),
    (N'Козлов Никита Романович', N'Клиент', N'px_client10', N'Test3-10!');

INSERT INTO Products (articule, name, category, description, manufacturer_id, exporter_id, price, measurement, quantity, discount, image_url) VALUES
    (N'PX-001', N'Клавиатура механическая K68', N'Клавиатуры', N'68 клавиш, USB-C, белая подсветка', 1, 1, 4290.5, N'шт.', 0, 0, N'images/PX-001.png'),
    (N'PX-002', N'Клавиатура мембранная K104', N'Клавиатуры', N'104 клавиши, USB, тихий ход', 2, 2, 1490, N'шт.', 32, 9.99, N'images/PX-002.png'),
    (N'PX-003', N'Клавиатура беспроводная Air 75', N'Клавиатуры', N'75 клавиш, Bluetooth, компактный корпус', 3, 3, 3690, N'шт.', 18, 10, N'images/PX-003.png'),
    (N'PX-004', N'Клавиатура TKL Pro', N'Клавиатуры', N'87 клавиш, механические переключатели', 4, 4, 5290, N'шт.', 49, 19.99, NULL),
    (N'PX-005', N'Клавиатура Slim Office', N'Клавиатуры', N'Низкопрофильные клавиши, USB', 5, 1, 2190, N'шт.', 62, 20, N'images/PX-005.png'),
    (N'PX-006', N'Мышь Gaming M7', N'Мыши', N'Оптический сенсор 12000 DPI, 6 кнопок', 2, 3, 2890, N'шт.', 10, 20.01, N'images/PX-006.png'),
    (N'PX-007', N'Мышь Silent M2', N'Мыши', N'Беспроводная, тихие кнопки', 3, 4, 1290, N'шт.', 0, 25, N'images/PX-007.png'),
    (N'PX-008', N'Мышь Ergo V1', N'Мыши', N'Вертикальная форма, USB', 4, 1, 2490.5, N'шт.', 3, 30, N'images/PX-008.png'),
    (N'PX-009', N'Мышь Travel Mini', N'Мыши', N'Bluetooth, компактная', 5, 2, 1690, N'шт.', 62, 5, N'images/PX-009.png'),
    (N'PX-010', N'Мышь Precision X', N'Мыши', N'Сенсор 26000 DPI, 8 кнопок', 1, 3, 4590, N'шт.', 35, 12, N'images/PX-010.png'),
    (N'PX-011', N'Гарнитура Sound H5', N'Гарнитуры', N'Закрытые чашки, микрофон, 3,5 мм', 3, 1, 2990, N'шт.', 31, 15, N'images/PX-011.png'),
    (N'PX-012', N'Гарнитура Air H9', N'Гарнитуры', N'Беспроводная, съемный микрофон', 4, 2, 6590, N'шт.', 26, 18, NULL),
    (N'PX-013', N'Гарнитура Office H1', N'Гарнитуры', N'USB, поворотный микрофон', 5, 3, 1990, N'шт.', 62, 0, N'images/PX-013.png'),
    (N'PX-014', N'Гарнитура Studio H7', N'Гарнитуры', N'50 мм динамики, регулируемое оголовье', 1, 4, 4790, N'шт.', 0, 7, N'images/PX-014.png'),
    (N'PX-015', N'Гарнитура Light H3', N'Гарнитуры', N'Легкая конструкция, 3,5 мм', 2, 1, 2390.5, N'шт.', 62, 22, N'images/PX-015.png'),
    (N'PX-016', N'Веб-камера Vision C1', N'Веб-камеры', N'720p, встроенный микрофон', 4, 3, 1590, N'шт.', 52, 10, N'images/PX-016.png'),
    (N'PX-017', N'Веб-камера Vision C2', N'Веб-камеры', N'1080p, автофокус', 5, 4, 3290, N'шт.', 21, 35, N'images/PX-017.png'),
    (N'PX-018', N'Веб-камера Stream C4', N'Веб-камеры', N'4K, шторка приватности', 1, 1, 7490, N'шт.', 31, 3, N'images/PX-018.png'),
    (N'PX-019', N'Веб-камера Meeting C3', N'Веб-камеры', N'1080p, широкоугольная оптика', 2, 2, 3890, N'шт.', 21, 14, N'images/PX-019.png'),
    (N'PX-020', N'Веб-камера Clip C5', N'Веб-камеры', N'1080p, поворотное крепление', 3, 3, 2690, N'шт.', 68, 20, N'images/PX-020.png'),
    (N'PX-021', N'Коврик Control S', N'Коврики', N'250×210 мм, тканевая поверхность', 5, 1, 490, N'шт.', 51, 24, N'images/PX-021.png'),
    (N'PX-022', N'Коврик Speed M', N'Коврики', N'350×280 мм, нескользящее основание', 1, 2, 790.5, N'шт.', 3, 0, N'images/PX-022.png'),
    (N'PX-023', N'Коврик Desk XL', N'Коврики', N'900×400 мм, прошитый край', 2, 3, 1490, N'шт.', 0, 11, N'images/PX-023.png'),
    (N'PX-024', N'Коврик RGB L', N'Коврики', N'800×300 мм, подсветка USB', 3, 4, 2190, N'шт.', 10, 27, NULL),
    (N'PX-025', N'Коврик Ergo Pad', N'Коврики', N'Подушка под запястье, 240×200 мм', 4, 1, 990, N'шт.', 22, 6, N'images/PX-025.png'),
    (N'PX-026', N'Концентратор Hub 4', N'USB-концентраторы', N'4 порта USB-A 3.0', 1, 3, 1390, N'шт.', 7, 16, N'images/PX-026.png'),
    (N'PX-027', N'Концентратор Hub 7', N'USB-концентраторы', N'7 портов USB-A, внешнее питание', 2, 4, 2990, N'шт.', 40, 19, N'images/PX-027.png'),
    (N'PX-028', N'Концентратор Type C 5', N'USB-концентраторы', N'USB-C, HDMI, 3 USB-A', 3, 1, 3590, N'шт.', 5, 21, N'images/PX-028.png'),
    (N'PX-029', N'Концентратор Travel 3', N'USB-концентраторы', N'3 порта USB-A, компактный корпус', 4, 2, 990.5, N'шт.', 36, 0, N'images/PX-029.png'),
    (N'PX-030', N'Концентратор Dock 8', N'USB-концентраторы', N'USB-C, HDMI, Ethernet, картридер', 5, 3, 5990, N'шт.', 0, 8, NULL);

INSERT INTO Orders (articule, status, order_give_point_id, created_at, give_date) VALUES
    (N'PX-O001', N'Новый', 1, '2026-11-04', '2026-11-06'),
    (N'PX-O002', N'В обработке', 2, '2026-11-06', '2026-11-09'),
    (N'PX-O003', N'Готов к выдаче', 3, '2026-11-08', '2026-11-12'),
    (N'PX-O004', N'Выдан', 4, '2026-11-10', '2026-11-15'),
    (N'PX-O005', N'Отменен', 1, '2026-11-12', '2026-11-14'),
    (N'PX-O006', N'Новый', 2, '2026-11-14', '2026-11-17'),
    (N'PX-O007', N'В обработке', 3, '2026-11-16', '2026-11-20'),
    (N'PX-O008', N'Готов к выдаче', 4, '2026-11-18', '2026-11-23'),
    (N'PX-O009', N'Выдан', 1, '2026-11-20', '2026-11-22'),
    (N'PX-O010', N'Отменен', 2, '2026-11-22', '2026-11-25'),
    (N'PX-O011', N'Новый', 3, '2026-11-24', '2026-11-28'),
    (N'PX-O012', N'В обработке', 4, '2026-11-26', '2026-12-01');

INSERT INTO Order_items (order_articule, product_articule, quantity) VALUES
    (N'PX-O001', N'PX-016', 4),
    (N'PX-O001', N'PX-020', 4),
    (N'PX-O001', N'PX-024', 4),
    (N'PX-O002', N'PX-024', 4),
    (N'PX-O002', N'PX-019', 2),
    (N'PX-O003', N'PX-012', 1),
    (N'PX-O003', N'PX-004', 2),
    (N'PX-O004', N'PX-016', 4),
    (N'PX-O004', N'PX-007', 3),
    (N'PX-O004', N'PX-009', 4),
    (N'PX-O005', N'PX-017', 3),
    (N'PX-O005', N'PX-013', 4),
    (N'PX-O006', N'PX-019', 3),
    (N'PX-O006', N'PX-008', 1),
    (N'PX-O007', N'PX-009', 2),
    (N'PX-O007', N'PX-020', 3),
    (N'PX-O007', N'PX-022', 1),
    (N'PX-O008', N'PX-023', 2),
    (N'PX-O008', N'PX-021', 3),
    (N'PX-O009', N'PX-010', 1),
    (N'PX-O009', N'PX-004', 4),
    (N'PX-O010', N'PX-021', 3),
    (N'PX-O010', N'PX-016', 1),
    (N'PX-O010', N'PX-003', 4),
    (N'PX-O011', N'PX-005', 3),
    (N'PX-O011', N'PX-001', 4),
    (N'PX-O012', N'PX-014', 1),
    (N'PX-O012', N'PX-004', 1);
GO
