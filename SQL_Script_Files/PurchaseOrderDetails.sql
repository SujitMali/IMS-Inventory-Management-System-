CREATE TABLE PurchaseOrderDetails (
    PurchaseOrderDetailId INT PRIMARY KEY IDENTITY(1,1),
    PurchaseOrderId INT NOT NULL REFERENCES PurchaseOrders(PurchaseOrderId),
    ProductId INT NOT NULL REFERENCES Products (ProductId),
    Quantity INT NOT NULL ,
    Price DECIMAL(9,2) NOT NULL,
    CreatedBy INT NOT NULL REFERENCES UserInfo(UserId),
    CreatedOn DATETIME NOT NULL DEFAULT GETDATE(),
    LastModifiedBy INT NULL REFERENCES UserInfo(UserId),
    LastModifiedOn DATETIME NULL
);
GO


--##########################################################################################
--##########################################################################################
GO
