CREATE TABLE Products (
    ProductId INT PRIMARY KEY IDENTITY(1,1),
    LKPProductCategoryId TINYINT NOT NULL REFERENCES LKPProductCategories(LKPProductCategoryId),
    ProductName VARCHAR(100) NOT NULL,
    ProductDesc VARCHAR(200),
    ModelNumber VARCHAR(50) NOT NULL,
    ShortCode VARCHAR(20),
    IsActive BIT DEFAULT 1,
    CreatedBy INT NOT NULL REFERENCES UserInfo(UserId),
    CreatedOn DATETIME DEFAULT GETDATE(),
    LastModifiedBy INT REFERENCES UserInfo(UserId),
    LastModifiedOn DATETIME
);
GO


INSERT INTO Products (LKPProductCategoryId, ProductName, ProductDesc, ModelNumber, ShortCode, CreatedBy)
VALUES
(1, 'iPhone 14 Pro Max', 'Apple flagship phone with A16 Bionic chip', 'IPH14PM', 'MOBTL-IPH14PM', 1),
(1, 'Samsung Galaxy S23 Ultra', 'Samsung high-end device with 200MP camera', 'SGS23U', 'MOBTL-SGS23U', 1),
(1, 'OnePlus 12R', 'Flagship killer with Snapdragon 8 Gen 2', 'OP12R', 'MOBTL-OP12R', 1),
(2, 'Sony WH-1000XM5', 'Noise-canceling wireless headphones', 'WH1000XM5', 'AUDDV-SNYXM5', 1),
(2, 'JBL Flip 6', 'Portable waterproof Bluetooth speaker', 'FLIP6', 'AUDDV-JBLF6', 1),
(3, 'MacBook Pro M2', 'Apple silicon M2 powered MacBook Pro', 'MBPM2', 'LAPTP-MBPM2', 1),
(3, 'Dell XPS 13', 'Compact ultra-portable laptop', 'DXPS13', 'LAPTP-DXPS13', 1),
(10, 'Sony PlayStation 5', 'Next-gen gaming console from Sony', 'PS5', 'GAMNG-PS5', 1),
(10, 'Xbox Series X', 'Microsoft 4K gaming console', 'XSX', 'GAMNG-XSX', 1);
GO


--( In USE)
CREATE OR ALTER PROCEDURE ProductsGetList
AS
/*
***********************************************************************************************
    Date            Modified By     Purpose of Modification
1   26June2025      Sujit Mali      Get List of all Available Products from Inventory.
***********************************************************************************************
*/
BEGIN
    SELECT 
        ProductId,
        ProductName
    FROM Products
    WHERE IsActive = 1
    ORDER BY ProductName
END
GO
