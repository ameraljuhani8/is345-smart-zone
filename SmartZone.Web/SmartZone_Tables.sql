-- Run this script in SQL Server Management Studio (SSMS)
CREATE DATABASE IS345_StoreDB;
GO
USE IS345_StoreDB;
GO

CREATE TABLE usersaccounts (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    name VARCHAR(50) NULL,
    pass VARCHAR(50) NULL,
    role VARCHAR(50) NULL
);

CREATE TABLE customer (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    name VARCHAR(50) NULL,
    email VARCHAR(50) NULL,
    job VARCHAR(50) NULL,
    married BIT NULL,
    gender VARCHAR(50) NULL,
    location VARCHAR(MAX) NULL
);

CREATE TABLE items (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    name VARCHAR(50) NULL,
    description VARCHAR(50) NULL,
    price DECIMAL(5,1) NULL,
    discount VARCHAR(50) NULL,
    category INT NULL,
    quantity INT NULL DEFAULT ((0)),
    imgfile VARCHAR(50) NULL
);

CREATE TABLE orders (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    custname VARCHAR(50) NOT NULL,
    orderdate DATE NOT NULL DEFAULT (GETDATE()),
    total INT NULL
);

CREATE TABLE orderline (
    id INT IDENTITY(1,1) PRIMARY KEY,
    itemname VARCHAR(50) NOT NULL,
    itemquant INT NOT NULL,
    itemprice DECIMAL(5,1) NULL,
    orderid INT NOT NULL
);

-- Optional sample admin account for quick login testing:
INSERT INTO usersaccounts (name, pass, role) VALUES ('admin', '1234', 'admin');
