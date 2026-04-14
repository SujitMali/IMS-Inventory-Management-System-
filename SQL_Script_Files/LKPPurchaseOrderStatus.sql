CREATE TABLE LKPPurchaseOrderStatus (
    LKPPurchaseOrderStatusId TINYINT PRIMARY KEY IDENTITY(1,1),
    PurchaseOrderStatus VARCHAR(30) NOT NULL UNIQUE,
    IsActive BIT DEFAULT 1,
    ShortCode VARCHAR(20) NOT NULL UNIQUE,
    CreatedBy INT NOT NULL REFERENCES UserInfo(UserId),
    CreatedOn DATETIME DEFAULT GETDATE(),
    LastModifiedBy INT REFERENCES UserInfo(UserId),
    LastModifiedOn DATETIME
);
GO

INSERT INTO LKPPurchaseOrderStatus (PurchaseOrderStatus, IsActive, ShortCode, CreatedBy)
VALUES 
('Order Placed', 1, 'OP', 1),
('Advance Paid', 1, 'AP', 1),
('Order Partially Received', 1, 'OPR', 1),
('Order Completely received', 1, 'OCR', 1),
('Completely Paid', 1, 'CP', 1),
('Cancelled and Closed', 1, 'CAC', 1),
('Completed and Closed', 1, 'COC', 1);
GO


--( IN USE )
CREATE OR ALTER PROCEDURE PurchaseOrderStatusGetList
AS
/*
***********************************************************************************************
    Date            Modified By     Purpose of Modification
1   26June2025      Sujit Mali      Get List of all Purchase Order Status.
***********************************************************************************************
*/
BEGIN
    SELECT 
        LKPPurchaseOrderStatusId,
        PurchaseOrderStatus,
		ShortCode
    FROM LKPPurchaseOrderStatus
    WHERE IsActive = 1
    ORDER BY PurchaseOrderStatus DESC
END
GO
