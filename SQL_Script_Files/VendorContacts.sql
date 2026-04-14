CREATE TABLE VendorContacts (
    VendorContactId INT PRIMARY KEY IDENTITY(1,1),
    VendorId INT NOT NULL REFERENCES Vendor(VendorId),
    Name VARCHAR(100) NOT NULL,
    Designation VARCHAR(50),
    Email VARCHAR(100) UNIQUE,
    Mobile VARCHAR(15) UNIQUE ,
    IsActive BIT DEFAULT 1,
    CreatedBy INT NOT NULL REFERENCES UserInfo(UserId),
    CreatedOn DATETIME DEFAULT GETDATE(),
    LastModifiedBy INT REFERENCES UserInfo(UserId),
    LastModifiedOn DATETIME
);
GO

--(In USE)
CREATE OR ALTER PROCEDURE VendorContactGetListByVendorId 
    @VendorId INT
AS
/*
*************************************************************************************************************
    Date            Modified By     Purpose of Modification
1   04July2025      Sujit Mali      Get list of All Vendor(with Mobile and Designation) Contacts by VendorId 
*************************************************************************************************************
*/
BEGIN
    SET NOCOUNT ON;

    SELECT 
        VendorContactId,
        Name,
        Mobile,
        Designation
    FROM VendorContacts
    WHERE IsActive = 1 AND VendorId = @VendorId
    ORDER BY Name;
END
GO






















INSERT INTO VendorContacts (VendorId, Name, Designation, Email, Mobile, IsActive, CreatedBy)
VALUES
(1, 'Anjali Mehta', 'Store Manager', 'anjali.mehta@unicornstore.in', '9023100001', 1, 1),
(2, 'Rohit Jadhav', 'Retail Sales Lead', 'rohit.jadhav@imaginestore.in', '9023100002', 1, 1),
(3, 'Sneha Kulkarni', 'Inventory Coordinator', 'sneha.kulkarni@iplanet.in', '9023100003', 1, 1),
(4, 'Amit Verma', 'Sales Associate', 'amit.verma@apple.com', '9023100004', 1, 1),
(5, 'Pooja Naik', 'Order Processing Executive', 'pooja.naik@imaginestore.in', '9023100005', 1, 1),
(1, 'Kunal Patil', 'Billing Executive', 'kunal.patil@unicornstore.in', '9023100006', 1, 1),
(2, 'Megha Rane', 'Customer Service Officer', 'megha.rane@imaginestore.in', '9023100007', 1, 1),
(3, 'Rahul Joshi', 'Operations Executive', 'rahul.joshi@iplanet.in', '9023100008', 1, 1),
(4, 'Divya Shetty', 'Retail Operations Manager', 'divya.shetty@apple.com', '9023100009', 1, 1),
(5, 'Nilesh Pawar', 'Delivery Coordinator', 'nilesh.pawar@imaginestore.in', '9023100010', 1, 1);
GO
