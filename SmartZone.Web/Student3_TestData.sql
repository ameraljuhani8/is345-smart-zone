-- Student 3 test data. Run it in SQL Server (SSMS or Visual Studio) AFTER Database_Tables.sql.
-- It is safe to run more than once.
USE IS345_StoreDB;
GO

-- 1) Passwords are now stored encrypted (SHA-256 + Base64, 44 characters).
--    Re-save the sample admin account from Database_Tables.sql:  admin / 1234
UPDATE usersaccounts
SET pass = 'A6xnQhbz4Vx2HuGl4lXwZ5U2I8iziLRFnhP5eNfIRvQ='
WHERE name = 'admin' AND pass = '1234';

IF NOT EXISTS (SELECT 1 FROM usersaccounts WHERE name = 'admin')
    INSERT INTO usersaccounts (name, pass, role)
    VALUES ('admin', 'A6xnQhbz4Vx2HuGl4lXwZ5U2I8iziLRFnhP5eNfIRvQ=', 'admin');

-- 2) Sample customers. The password of all of them is: 1111
IF NOT EXISTS (SELECT 1 FROM usersaccounts WHERE name = 'aiman')
BEGIN
    INSERT INTO usersaccounts (name, pass, role)
    VALUES ('aiman', 'D/4avRoIIVNTwjPW4AlhPpXuxCU4Mqdhryj/N6xaFQw=', 'customer');
    INSERT INTO customer (name, email, job, married, gender, location)
    VALUES ('aiman', 'aiman@example.com', 'teacher', 1, 'male', 'Jeddah');
END

IF NOT EXISTS (SELECT 1 FROM usersaccounts WHERE name = 'ali')
BEGIN
    INSERT INTO usersaccounts (name, pass, role)
    VALUES ('ali', 'D/4avRoIIVNTwjPW4AlhPpXuxCU4Mqdhryj/N6xaFQw=', 'customer');
    INSERT INTO customer (name, email, job, married, gender, location)
    VALUES ('ali', 'ali@example.com', 'engineer', 0, 'male', 'Madinah');
END

IF NOT EXISTS (SELECT 1 FROM usersaccounts WHERE name = 'yaz')
BEGIN
    INSERT INTO usersaccounts (name, pass, role)
    VALUES ('yaz', 'D/4avRoIIVNTwjPW4AlhPpXuxCU4Mqdhryj/N6xaFQw=', 'customer');
    INSERT INTO customer (name, email, job, married, gender, location)
    VALUES ('yaz', 'yaz@example.com', 'doctor', 1, 'female', 'Makkah');
END

-- 3) Sample orders and order lines for the Purchase Report
--    (report totals: aiman 330, ali 749, yaz 1091)
IF NOT EXISTS (SELECT 1 FROM orders WHERE custname IN ('aiman', 'ali', 'yaz'))
BEGIN
    DECLARE @o INT;

    INSERT INTO orders (custname, orderdate, total) VALUES ('aiman', '2026-11-01', 200);
    SET @o = SCOPE_IDENTITY();
    INSERT INTO orderline (itemname, itemquant, itemprice, orderid) VALUES ('Phone A', 1, 120.0, @o);
    INSERT INTO orderline (itemname, itemquant, itemprice, orderid) VALUES ('Phone Case', 2, 40.0, @o);

    INSERT INTO orders (custname, orderdate, total) VALUES ('aiman', '2026-11-10', 130);
    SET @o = SCOPE_IDENTITY();
    INSERT INTO orderline (itemname, itemquant, itemprice, orderid) VALUES ('Charger', 1, 130.0, @o);

    INSERT INTO orders (custname, orderdate, total) VALUES ('ali', '2026-11-05', 749);
    SET @o = SCOPE_IDENTITY();
    INSERT INTO orderline (itemname, itemquant, itemprice, orderid) VALUES ('Phone B', 1, 749.0, @o);

    INSERT INTO orders (custname, orderdate, total) VALUES ('yaz', '2026-11-02', 600);
    SET @o = SCOPE_IDENTITY();
    INSERT INTO orderline (itemname, itemquant, itemprice, orderid) VALUES ('Phone C', 1, 600.0, @o);

    INSERT INTO orders (custname, orderdate, total) VALUES ('yaz', '2026-11-15', 491);
    SET @o = SCOPE_IDENTITY();
    INSERT INTO orderline (itemname, itemquant, itemprice, orderid) VALUES ('Headset', 1, 491.0, @o);
END
GO
