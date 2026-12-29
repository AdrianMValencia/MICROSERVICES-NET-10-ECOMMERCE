CREATE DATABASE IF NOT EXISTS eCommerceProductsServiceDb;
USE eCommerceProductsServiceDb;


DROP TABLE IF EXISTS __efmigrationshistory;
CREATE TABLE __efmigrationshistory (
MigrationId varchar(150) NOT NULL,
ProductVersion varchar(32) NOT NULL,
PRIMARY KEY (MigrationId)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;


LOCK TABLES __efmigrationshistory WRITE;
INSERT INTO __efmigrationshistory VALUES ('20251108051950_InitialMigration','9.0.10');
UNLOCK TABLES;

DROP TABLE IF EXISTS Products;
CREATE TABLE Products (
ProductID char(36) NOT NULL,
Name longtext NOT NULL,
Category longtext NOT NULL,
UnitPrice decimal(18,2) NOT NULL,
StockQuantity int NOT NULL,
PRIMARY KEY (ProductID)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

LOCK TABLES Products WRITE;
INSERT INTO Products VALUES ('019a5cf7-ff90-7b2a-ba53-53812c356fd6','New Product','New Category',19.99,150);
UNLOCK TABLES;