-- Demo data from Fahad's database (sent 2026-12-07), so every machine shows the same store.
-- Customer names, emails and locations were tidied up for the demo (yaz is now Yazan).
-- Run it in SQL Server AFTER Database_Tables.sql, instead of Student3_TestData.sql.
-- It empties all five tables first, so it is safe to run more than once.
-- Passwords: admin and Fahad use 1234, the customers use 1111.
-- Item names must be unique: the cart and Buy find items by name.
-- That is why the white iPhone 17 is called 'iPhone 17 White' here.
USE IS345_StoreDB;
GO

TRUNCATE TABLE orderline;
TRUNCATE TABLE orders;
TRUNCATE TABLE customer;
TRUNCATE TABLE usersaccounts;
TRUNCATE TABLE items;
GO

INSERT INTO items (name, description, price, discount, category, quantity, imgfile)
VALUES
    ('iPhone 17', 'iphone17 black 256GB Apple A19', 3999.0, 'No', 1, 99, '48a185e7857c42d2b8be2e1ae2797544.jpg'),
    ('iPhone 17 White', 'iphone17 white 256GB Apple A19', 3999.0, 'No', 1, 100, '053d43f9ba7a41dd973c675402351b39.jpg'),
    ('iPhone 18 Pro', 'iphone18 256GB Burgundy 5G Apple A20 Pro', 5699.0, 'No', 1, 99, '3c446f5cc3c34626887dc135fa8d2a9d.jpg'),
    ('iPhone 12', 'iphone12 256GB 1GB RAM White 5G Apple A14 Bionic', 1500.0, 'Yes', 1, 48, 'eb03441b148f4c38be2b65729ec9ffa4.jpg'),
    ('vivo Y36', 'vivo Y36 256GB 8GB RAM Mystic Black 5G', 850.0, 'Yes', 2, 68, 'd15e826676f841618e9d11cd4318ce99.jpg'),
    ('Xiaomi Note12', 'Xiaomi 256GB 8GB RAM Onyx Grey 5G', 999.0, 'No', 2, 80, '50880cf7a5594e9e8aca6eae186bc0ef.jpg'),
    ('Xiaomi 14 Ultra', '512GB 16GB RAM White 5G  Snapdragon 8 Gen 3 (4 nm)', 4999.0, 'No', 2, 99, 'f671da82b72a4224a710328291998461.jpg'),
    ('Samsung S24 Ultra', '256GB 12GB RAM Titanium Grey 5G Snapdragon 8 Gen3', 5149.0, 'No', 3, 99, 'a08bf5e21d63498d8efa00f2adb255c0.jpg'),
    ('Samsung S25 Ultra', '512GB 12GB RAM Titanium Black 5G', 5499.0, 'No', 3, 98, '439d47a8aa6f4e74b4cff95bc07bce4e.jpg'),
    ('Samsung Galaxy M54', '128GB 8GB RAM Dark Blue 5G Exynos', 1300.0, 'Yes', 3, 48, '5a8eb28f371a4309bba02c77bf705f89.jpg');

INSERT INTO usersaccounts (name, pass, role)
VALUES
    ('admin', 'A6xnQhbz4Vx2HuGl4lXwZ5U2I8iziLRFnhP5eNfIRvQ=', 'admin'),
    ('Ayman', 'D/4avRoIIVNTwjPW4AlhPpXuxCU4Mqdhryj/N6xaFQw=', 'customer'),
    ('Ali', 'D/4avRoIIVNTwjPW4AlhPpXuxCU4Mqdhryj/N6xaFQw=', 'customer'),
    ('Yazan', 'D/4avRoIIVNTwjPW4AlhPpXuxCU4Mqdhryj/N6xaFQw=', 'customer'),
    ('Fahad', 'A6xnQhbz4Vx2HuGl4lXwZ5U2I8iziLRFnhP5eNfIRvQ=', 'admin'),
    ('Anas', 'D/4avRoIIVNTwjPW4AlhPpXuxCU4Mqdhryj/N6xaFQw=', 'customer');

INSERT INTO customer (name, email, job, married, gender, location)
VALUES
    ('Ayman', 'ayman@example.com', 'teacher', 1, 'male', 'Jeddah'),
    ('Ali', 'ali@example.com', 'engineer', 0, 'male', 'Madinah'),
    ('Yazan', 'yazan@example.com', 'doctor', 1, 'male', 'Makkah'),
    ('Fahad', 'fahad@example.com', 'student', 0, 'male', 'Madinah'),
    ('Anas', 'anas@example.com', 'student', 0, 'male', 'Riyadh');

-- The order lines point at order ids 8 to 15, so the orders keep those ids.
SET IDENTITY_INSERT orders ON;
INSERT INTO orders (Id, custname, orderdate, total)
VALUES
    (8, 'Ali', '2026-12-05', 1500),
    (9, 'Yazan', '2026-12-05', 5699),
    (10, 'Yazan', '2026-12-05', 1300),
    (11, 'Ayman', '2026-12-05', 850),
    (12, 'Fahad', '2026-12-05', 3650),
    (13, 'Anas', '2026-12-06', 10998),
    (14, 'Anas', '2026-12-07', 5149),
    (15, 'Anas', '2026-12-07', 8998);
SET IDENTITY_INSERT orders OFF;

INSERT INTO orderline (itemname, itemquant, itemprice, orderid)
VALUES
    ('iPhone 12', 1, 1500.0, 8),
    ('iPhone 18 Pro', 1, 5699.0, 9),
    ('Samsung Galaxy M54', 1, 1300.0, 10),
    ('vivo Y36', 1, 850.0, 11),
    ('iPhone 12', 1, 1500.0, 12),
    ('vivo Y36', 1, 850.0, 12),
    ('Samsung Galaxy M54', 1, 1300.0, 12),
    ('Samsung S25 Ultra', 2, 5499.0, 13),
    ('Samsung S24 Ultra', 1, 5149.0, 14),
    ('iPhone 17', 1, 3999.0, 15),
    ('Xiaomi 14 Ultra', 1, 4999.0, 15);
GO
