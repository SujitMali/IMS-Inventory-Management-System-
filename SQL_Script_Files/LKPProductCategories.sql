CREATE TABLE LKPProductCategories (
    LKPProductCategoryId TINYINT PRIMARY KEY IDENTITY(1,1),
    ProductCategory VARCHAR(100) NOT NULL,
    Description VARCHAR(250),
    IsActive BIT DEFAULT 1,
    ShortCode VARCHAR(20),
    CreatedBy INT NOT NULL REFERENCES UserInfo(UserId),
    CreatedOn DATETIME DEFAULT GETDATE(),
    LastModifiedBy INT REFERENCES UserInfo(UserId),
    LastModifiedOn DATETIME
);
GO

INSERT INTO LKPProductCategories (ProductCategory, Description, ShortCode, CreatedBy)
VALUES
('Mobiles & Tablets',        'Smartphones, tablets, and related portable devices',     'MOBTL', 1),
('Audio Devices',            'Headphones, speakers, soundbars, and audio systems',     'AUDDV', 1),
('Laptop & Desktop',         'Laptops, desktops, and all-in-one systems',              'LAPTP', 1),
('Computer Peripherals',     'Keyboards, mice, printers, webcams, etc.',               'PERPH', 1),
('Smart Home Devices',       'Home automation gadgets like lights, plugs, sensors',    'SMHOM', 1),
('Smart Wearables',          'Smartwatches, fitness bands, trackers, etc.',            'WEARB', 1),
('Cameras & Accessories',    'DSLRs, action cams, tripods, lenses',                    'CAMAC', 1),
('Power Banks',              'Portable chargers and battery banks',                    'PWRBK', 1),
('Storage Devices',          'Hard disks, SSDs, memory cards, pen drives',             'STRGE', 1),
('Gaming',                   'Consoles, gamepads, gaming accessories',                 'GAMNG', 1);
GO

--( IN USE )
CREATE OR ALTER PROCEDURE ProductCategoriesGetList
AS
/*
***********************************************************************************************
    Date            Modified By     Purpose of Modification
1   26June2025      Sujit Mali      Get List of all Product Categories.
***********************************************************************************************
*/
BEGIN
    SELECT 
        LKPProductCategoryId,
        ProductCategory
    FROM LKPProductCategories
    WHERE IsActive = 1
    ORDER BY ProductCategory
END
GO
