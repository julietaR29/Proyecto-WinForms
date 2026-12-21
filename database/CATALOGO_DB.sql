/*
    Gestión de Artículos — Script de base de datos
    SQL Server (SQLEXPRESS, LocalDB o instancia completa)

    Cómo ejecutarlo:
      - En SSMS: abrir el archivo y presionar F5
      - Por consola:
        sqlcmd -S localhost\SQLEXPRESS -i database\CATALOGO_DB.sql

    El script es idempotente: se puede ejecutar varias veces sin romper nada.
*/

-- 1) Crear la base si no existe
IF DB_ID('CATALOGO_DB') IS NULL
    CREATE DATABASE CATALOGO_DB;
GO

USE CATALOGO_DB;
GO

-- 2) Crear las tablas si no existen
IF OBJECT_ID('ARTICULOS') IS NULL
BEGIN
    CREATE TABLE CATEGORIAS (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Descripcion NVARCHAR(100) NOT NULL
    );

    CREATE TABLE MARCAS (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Descripcion NVARCHAR(100) NOT NULL
    );

    CREATE TABLE ARTICULOS (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Codigo      NVARCHAR(50)  NOT NULL,
        Nombre      NVARCHAR(100) NOT NULL,
        Descripcion NVARCHAR(500) NOT NULL DEFAULT '',
        IdMarca     INT           NOT NULL FOREIGN KEY REFERENCES MARCAS (Id),
        IdCategoria INT           NOT NULL FOREIGN KEY REFERENCES CATEGORIAS (Id),
        ImagenUrl   NVARCHAR(300) NULL,
        Precio      DECIMAL(18,2) NOT NULL
    );
END
GO

-- 3) Datos de ejemplo (solo si las tablas están vacías)
IF NOT EXISTS (SELECT 1 FROM CATEGORIAS)
    INSERT INTO CATEGORIAS (Descripcion) VALUES
        ('Celulares'), ('Televisores'), ('Audio'), ('Notebooks'), ('Accesorios');

IF NOT EXISTS (SELECT 1 FROM MARCAS)
    INSERT INTO MARCAS (Descripcion) VALUES
        ('Apple'), ('Samsung'), ('LG'), ('Xiaomi'), ('Sony');

IF NOT EXISTS (SELECT 1 FROM ARTICULOS)
    INSERT INTO ARTICULOS (Codigo, Nombre, Descripcion, IdMarca, IdCategoria, ImagenUrl, Precio) VALUES
        ('AP001', 'iPhone 13',          '128 GB, pantalla 6.1 pulgadas',          1, 1, NULL, 899999.00),
        ('SS001', 'Galaxy S23',         '256 GB, pantalla 6.1 pulgadas',          2, 1, NULL, 749999.00),
        ('XI001', 'Xiaomi Redmi Note 12','128 GB, batería de 5000 mAh',           4, 1, NULL, 329999.00),
        ('LG001', 'Smart TV LG 55"',    '4K UHD, 55 pulgadas',                    3, 2, NULL, 659999.00),
        ('SN001', 'Sony WH-1000XM5',    'Audífonos con cancelación de ruido',      5, 3, NULL, 449999.00);
GO

PRINT 'Base CATALOGO_DB lista para usar.';
