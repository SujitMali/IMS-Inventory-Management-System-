CREATE TABLE Vendor (
    VendorId INT PRIMARY KEY IDENTITY(1,1),
    VendorName VARCHAR(100) NOT NULL,
    Address VARCHAR(200) NOT NULL,
    City VARCHAR(50) NOT NULL,
    State VARCHAR(50) NOT NULL,
    PostCode VARCHAR(20) NOT NULL,
    Phone VARCHAR(20) NOT NULL UNIQUE,
    Email VARCHAR(100) UNIQUE,
    Mobile VARCHAR(15) ,
    WebSite VARCHAR(100),
    IsActive BIT DEFAULT 1,
    CreatedBy INT NOT NULL REFERENCES UserInfo(UserId),
    CreatedOn DATETIME DEFAULT GETDATE(),
    LastModifiedBy INT REFERENCES UserInfo(UserId),
    LastModifiedOn DATETIME
);
GO


--(In USE)
CREATE OR ALTER PROCEDURE VendorGetList
AS
/*
***********************************************************************************************
    Date            Modified By     Purpose of Modification
1   04July2025      Sujit Mali      Get list of All Active Vendors
***********************************************************************************************
*/
BEGIN
    SET NOCOUNT ON;

    SELECT 
        VendorId,
        VendorName
    FROM Vendor
    WHERE IsActive = 1
    ORDER BY VendorName;
END
GO













INSERT INTO Vendor (VendorName, Address, City, State, PostCode, Phone, Email, Mobile, WebSite, IsActive, CreatedBy)
VALUES
('Unicorn Store - Phoenix Mall', 'UG-39, Phoenix Market City, Viman Nagar', 'Pune', 'Maharashtra', '411014', '020-40080001', 'support@unicornstore.in', '9023000001', 'https://www.unicornstore.in', 1, 1),
('Imagine Store - Pavilion Mall', 'Shop No. 14, The Pavilion Mall, Senapati Bapat Road', 'Pune', 'Maharashtra', '411016', '020-40080002', 'info@imaginestore.in', '9023000002', 'https://www.imagineonline.store', 1, 1),
('iPlanet Store - Westend Mall', 'Shop No. UG-5, Westend Mall, Aundh', 'Pune', 'Maharashtra', '411007', '020-40080003', 'support@iplanet.in', '9023000003', 'https://www.iplanet.in', 1, 1),
('Apple BKC', 'Jio World Drive, Bandra Kurla Complex', 'Mumbai', 'Maharashtra', '400051', '022-40080004', 'contact@apple.com', '9023000004', 'https://www.apple.com/in/retail/bkc/', 1, 1),
('Imagine Store - Empress Mall', 'Shop No. G-12, Empress City Mall, Near Gandhi Sagar Lake', 'Nagpur', 'Maharashtra', '440018', '0712-40080005', 'nagpur@imaginestore.in', '9023000005', 'https://www.imagineonline.store', 1, 1);
GO
