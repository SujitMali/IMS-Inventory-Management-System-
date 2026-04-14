CREATE TABLE PurchaseOrderDocuments (
    PurchaseOrderDocumentId INT PRIMARY KEY IDENTITY(1,1),
    PurchaseOrderId INT NOT NULL REFERENCES PurchaseOrders(PurchaseOrderId),
    DocumentName NVARCHAR(200) NOT NULL,
    DocumentFileName NVARCHAR(200) NOT NULL,
    Notes NVARCHAR(200) NULL,
    CreatedBy INT NOT NULL REFERENCES UserInfo(UserId),
    CreatedOn DATETIME NOT NULL DEFAULT GETDATE(),
    LastModifiedBy INT NULL REFERENCES UserInfo(UserId),
    LastModifiedOn DATETIME NULL
);
GO

--##########################################################################################
--##########################################################################################
GO









