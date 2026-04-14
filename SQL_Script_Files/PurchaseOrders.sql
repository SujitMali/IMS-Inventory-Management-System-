CREATE TABLE PurchaseOrders (
    PurchaseOrderId INT PRIMARY KEY IDENTITY(1,1),
    PODate DATE NOT NULL,
    POSrNumber VARCHAR(20) NOT NULL UNIQUE,
    VendorId INT NOT NULL REFERENCES Vendor(VendorId),
    VendorContactId INT NULL REFERENCES VendorContacts(VendorContactId),
    OrderNotes NVARCHAR(200),
    ExpectedDeliveryDate DATE NULL,
    ActualDeliveryDate DATE NULL,
    LKPPurchaseOrderStatusId TINYINT NOT NULL REFERENCES LKPPurchaseOrderStatus(LKPPurchaseOrderStatusId),
    PaymentTerms NVARCHAR(200) NULL,
    InvoiceReceived BIT NOT NULL DEFAULT 0,
    CreatedBy INT NOT NULL REFERENCES UserInfo(UserId),
    CreatedOn DATETIME NOT NULL DEFAULT GETDATE(),
    LastModifiedBy INT NULL REFERENCES UserInfo(UserId),
    LastModifiedOn DATETIME NULL
);
GO


--##########################################################################################
--##########################################################################################
GO

--( IN USE )
CREATE OR ALTER PROCEDURE PurchaseOrdersGetList
    @PageNumber INT = 1,
    @PageSize INT = 10,
    @VendorName VARCHAR(100) = NULL,
    @StartDate DATE = NULL,
    @EndDate DATE = NULL,
    @CategoryId INT = NULL,
    @ProductIdList VARCHAR(MAX) = NULL,
    @StatusIds VARCHAR(MAX) = NULL,
    @SortColumn VARCHAR(50) = 'PO Date',
    @SortDirection VARCHAR(4) = 'DESC'
AS
/*
***********************************************************************************************
    Date            Modified By     Purpose of Modification
1   01July2025      Sujit Mali      Get List of Purchase Orders without Filter.
2	01July2025		Sujit Mali		Applied Vendor Search filter
3	02July2025		Sujit Mali		Added Start & End Date, Product Category filter
4	02July2025		Sujit Mali		Added Product, Order Status Search Filter
5	02July2025		Sujit Mali		Applied Sorting and Pagination
***********************************************************************************************
*/
BEGIN
    SET NOCOUNT ON;

    IF @SortColumn = 'PO Date' SET @SortColumn = 'PODate';
    IF @SortColumn = 'Exp. Delvry' SET @SortColumn = 'ExpectedDeliveryDate';
    IF @SortColumn = 'Vendor' SET @SortColumn = 'VendorName';
    IF @SortColumn = 'Total Price' SET @SortColumn = 'TotalPrice';

    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

    DECLARE @SQL NVARCHAR(MAX) = '
    WITH FilteredPO AS (
        SELECT 
            poh.PurchaseOrderId,
            poh.PODate,
            poh.ExpectedDeliveryDate,
            v.VendorName,
            ISNULL(SUM(pod.Quantity * pod.Price), 0) AS TotalPrice
        FROM PurchaseOrders poh
        INNER JOIN Vendor v ON poh.VendorId = v.VendorId
        LEFT JOIN PurchaseOrderDetails pod ON poh.PurchaseOrderId = pod.PurchaseOrderId
        LEFT JOIN Products p ON pod.ProductId = p.ProductId
        WHERE 
            (@VendorName IS NULL OR v.VendorName LIKE ''%'' + @VendorName + ''%'')
            AND (@StartDate IS NULL OR poh.PODate >= @StartDate)
            AND (@EndDate IS NULL OR poh.PODate <= @EndDate)
            AND (@CategoryId IS NULL OR p.LKPProductCategoryId = @CategoryId)
            AND (
                @ProductIdList IS NULL OR 
                EXISTS (
                    SELECT 1 
                    FROM STRING_SPLIT(@ProductIdList, '','') pid
                    WHERE TRY_CAST(pid.value AS INT) = pod.ProductId
                )
            )
            AND (
                @StatusIds IS NULL OR 
                EXISTS (
                    SELECT 1 
                    FROM STRING_SPLIT(@StatusIds, '','') sid
                    WHERE TRY_CAST(sid.value AS TINYINT) = poh.LKPPurchaseOrderStatusId
                )
            )
        GROUP BY poh.PurchaseOrderId, poh.PODate, poh.ExpectedDeliveryDate, v.VendorName
    )
    SELECT PurchaseOrderId
    INTO #TempPO
    FROM FilteredPO
    ORDER BY ' + QUOTENAME(@SortColumn) + ' ' + @SortDirection + '
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

    SELECT 
        po.PurchaseOrderId AS [PurchaseOrderId], 
        po.POSrNumber AS [PO Number],
        pr.ProductName AS [Product],
        d.Quantity AS [Quantity],
        d.Price AS [Price],
        po.PODate AS [PO Date],
        po.ExpectedDeliveryDate AS [Expected Del Date],
        v.VendorName AS [Vendor],
        vc.Name AS [Vendor Contact],
        s.PurchaseOrderStatus AS [Status]
    FROM #TempPO t
    INNER JOIN PurchaseOrders po ON t.PurchaseOrderId = po.PurchaseOrderId
    INNER JOIN Vendor v ON po.VendorId = v.VendorId
    LEFT JOIN VendorContacts vc ON po.VendorContactId = vc.VendorContactId
    INNER JOIN LKPPurchaseOrderStatus s ON po.LKPPurchaseOrderStatusId = s.LKPPurchaseOrderStatusId
    LEFT JOIN PurchaseOrderDetails d ON po.PurchaseOrderId = d.PurchaseOrderId
    LEFT JOIN Products pr ON d.ProductId = pr.ProductId;

    SELECT COUNT(DISTINCT poh.PurchaseOrderId) AS TotalRecords
    FROM PurchaseOrders poh
    INNER JOIN Vendor v ON poh.VendorId = v.VendorId
    LEFT JOIN PurchaseOrderDetails pod ON poh.PurchaseOrderId = pod.PurchaseOrderId
    LEFT JOIN Products p ON pod.ProductId = p.ProductId
    WHERE 
        (@VendorName IS NULL OR v.VendorName LIKE ''%'' + @VendorName + ''%'')
        AND (@StartDate IS NULL OR poh.PODate >= @StartDate)
        AND (@EndDate IS NULL OR poh.PODate <= @EndDate)
        AND (@CategoryId IS NULL OR p.LKPProductCategoryId = @CategoryId)
        AND (
            @ProductIdList IS NULL OR 
            EXISTS (
                SELECT 1 
                FROM STRING_SPLIT(@ProductIdList, '','') pid
                WHERE TRY_CAST(pid.value AS INT) = pod.ProductId
            )
        )
        AND (
            @StatusIds IS NULL OR 
            EXISTS (
                SELECT 1 
                FROM STRING_SPLIT(@StatusIds, '','') sid
                WHERE TRY_CAST(sid.value AS TINYINT) = poh.LKPPurchaseOrderStatusId
            )
        );

    DROP TABLE #TempPO;';

    EXEC sp_executesql 
        @SQL, 
        N'@PageSize INT, @Offset INT, @VendorName VARCHAR(100), @StartDate DATE, @EndDate DATE, @CategoryId INT, @ProductIdList VARCHAR(MAX), @StatusIds VARCHAR(MAX)',
        @PageSize = @PageSize, 
        @Offset = @Offset, 
        @VendorName = @VendorName, 
        @StartDate = @StartDate, 
        @EndDate = @EndDate, 
        @CategoryId = @CategoryId, 
        @ProductIdList = @ProductIdList, 
        @StatusIds = @StatusIds;
END;
GO


--( IN USE )
CREATE OR ALTER PROCEDURE PurchaseOrdersGetById 
    @PurchaseOrderId INT
AS
/*
***********************************************************************************************
    Date            Modified By     Purpose of Modification
1   04July2025      Sujit Mali      Get PurchaseOrderDetails by PurchaseOrderId.
***********************************************************************************************
*/
BEGIN
    SET NOCOUNT ON;

    SELECT 
        po.PurchaseOrderId,
        po.POSrNumber,
        po.PODate,
        po.VendorId,
        po.VendorContactId,
        po.ExpectedDeliveryDate,
		po.ActualDeliveryDate,     
        po.OrderNotes,
        po.PaymentTerms,
        po.InvoiceReceived,
        po.LKPPurchaseOrderStatusId
    FROM PurchaseOrders po
    WHERE po.PurchaseOrderId = @PurchaseOrderId;

    SELECT 
        dtl.PurchaseOrderDetailId,
        dtl.ProductId,
        pr.ProductName,
        dtl.Quantity,
        dtl.Price
    FROM PurchaseOrderDetails dtl
    INNER JOIN Products pr ON dtl.ProductId = pr.ProductId
    WHERE dtl.PurchaseOrderId = @PurchaseOrderId;

    SELECT 
        doc.PurchaseOrderDocumentId,
        doc.DocumentName,
        doc.DocumentFileName,
        doc.Notes
    FROM PurchaseOrderDocuments doc
    WHERE doc.PurchaseOrderId = @PurchaseOrderId;
END;
GO


--##########################################################################################
--##########################################################################################
GO

--( IN USE )
CREATE TYPE PurchaseOrderDetailsType AS TABLE 
(
    ProductId INT,
    Quantity INT,
    Price DECIMAL(9,2),
    CreatedBy INT
);
GO


--( IN USE )
CREATE TYPE PurchaseOrderDocumentsType AS TABLE
(
    DocumentName NVARCHAR(200),
    DocumentFileName NVARCHAR(200),
    Notes NVARCHAR(200),
    CreatedBy INT
);
GO


CREATE OR ALTER PROCEDURE PurchaseOrderUpsert
(
    @PurchaseOrderId INT,
    @PODate DATE,
    @VendorId INT,
    @VendorContactId INT,
    @OrderNotes NVARCHAR(200) = NULL,
    @ExpectedDeliveryDate DATE = NULL,
    @LKPPurchaseOrderStatusId INT,
    @PaymentTerms NVARCHAR(200) = NULL,
    @InvoiceReceived BIT = 0,
    @CreatedBy INT,
    @LastModifiedBy INT,
    @OrderDetails PurchaseOrderDetailsType READONLY,
    @Documents PurchaseOrderDocumentsType READONLY,
    @IsSuccess BIT OUTPUT
)
AS
/*
***********************************************************************************************
    Date            Modified By     Purpose of Modification
1   06July2025      Sujit Mali      Insert new Purchase Order Id and update the Existing one.
2   07July2025      Sujit Mali      Made Changes to avoid unnecessary LastModified updates.
3   08July2025      Sujit Mali      Set ActualDeliveryDate when status indicates delivery
***********************************************************************************************
*/
BEGIN
    SET NOCOUNT ON;
    SET @IsSuccess = 0; 
    BEGIN TRANSACTION;

    BEGIN TRY
        IF (@PurchaseOrderId IS NULL OR @PurchaseOrderId = 0)
        BEGIN
            DECLARE @CurrentYear VARCHAR(4) = CAST(YEAR(GETDATE()) AS VARCHAR);
            DECLARE @NextNumber INT;

            SELECT @NextNumber = ISNULL(MAX(CAST(RIGHT(PoSrNumber, 6) AS INT)), 0) + 1
            FROM PurchaseOrders
            WHERE PoSrNumber LIKE 'IMS-PO-' + @CurrentYear + '%';

            DECLARE @PoSrnNumber VARCHAR(30) = 
                'IMS-PO-' + @CurrentYear + '-' + RIGHT('000000' + CAST(@NextNumber AS VARCHAR), 6);

            INSERT INTO PurchaseOrders (
                PODate, PoSrNumber, VendorId, VendorContactId,
                OrderNotes, ExpectedDeliveryDate, LKPPurchaseOrderStatusId,
                PaymentTerms, InvoiceReceived, CreatedBy
            )
            VALUES (
                @PODate, @PoSrnNumber, @VendorId, @VendorContactId,
                @OrderNotes, @ExpectedDeliveryDate, @LKPPurchaseOrderStatusId,
                @PaymentTerms, @InvoiceReceived, @CreatedBy
            );

            SET @PurchaseOrderId = SCOPE_IDENTITY();
        END
        ELSE
        BEGIN
            IF @LKPPurchaseOrderStatusId IN (3, 4, 7)
            BEGIN
                UPDATE PurchaseOrders
                SET 
                    PODate = @PODate,
                    VendorId = @VendorId,
                    VendorContactId = @VendorContactId,
                    OrderNotes = @OrderNotes,
                    ExpectedDeliveryDate = @ExpectedDeliveryDate,
                    LKPPurchaseOrderStatusId = @LKPPurchaseOrderStatusId,
                    PaymentTerms = @PaymentTerms,
                    InvoiceReceived = @InvoiceReceived,
                    ActualDeliveryDate = ISNULL(ActualDeliveryDate, GETDATE()),
                    LastModifiedBy = @LastModifiedBy,
                    LastModifiedOn = GETDATE()
                WHERE PurchaseOrderId = @PurchaseOrderId;
            END
            ELSE
            BEGIN
                UPDATE PurchaseOrders
                SET 
                    PODate = @PODate,
                    VendorId = @VendorId,
                    VendorContactId = @VendorContactId,
                    OrderNotes = @OrderNotes,
                    ExpectedDeliveryDate = @ExpectedDeliveryDate,
                    LKPPurchaseOrderStatusId = @LKPPurchaseOrderStatusId,
                    PaymentTerms = @PaymentTerms,
                    InvoiceReceived = @InvoiceReceived,
                    LastModifiedBy = @LastModifiedBy,
                    LastModifiedOn = GETDATE()
                WHERE PurchaseOrderId = @PurchaseOrderId;
            END
        END

        UPDATE purchaseDetailRecord
        SET 
            purchaseDetailRecord.Quantity = orderInputItem.Quantity,
            purchaseDetailRecord.Price = orderInputItem.Price,
            purchaseDetailRecord.LastModifiedBy = orderInputItem.CreatedBy,
            purchaseDetailRecord.LastModifiedOn = GETDATE()
        FROM PurchaseOrderDetails purchaseDetailRecord
        INNER JOIN @OrderDetails orderInputItem 
            ON purchaseDetailRecord.PurchaseOrderId = @PurchaseOrderId 
            AND purchaseDetailRecord.ProductId = orderInputItem.ProductId
        WHERE 
            ISNULL(purchaseDetailRecord.Quantity, -1) <> ISNULL(orderInputItem.Quantity, -1)
            OR ISNULL(purchaseDetailRecord.Price, -1.0) <> ISNULL(orderInputItem.Price, -1.0);

        INSERT INTO PurchaseOrderDetails
        (
            PurchaseOrderId, ProductId, Quantity, Price,
            CreatedBy, CreatedOn
        )
        SELECT
            @PurchaseOrderId, ProductId, Quantity, Price,
            CreatedBy, GETDATE()
        FROM @OrderDetails newOrderItem
        WHERE NOT EXISTS (
            SELECT 1 
            FROM PurchaseOrderDetails existingOrderItem
            WHERE existingOrderItem.PurchaseOrderId = @PurchaseOrderId 
              AND existingOrderItem.ProductId = newOrderItem.ProductId
        );

        UPDATE docDataRecord
        SET 
            docDataRecord.DocumentName = ISNULL(documentInput.DocumentName, docDataRecord.DocumentName),
            docDataRecord.Notes = ISNULL(documentInput.Notes, docDataRecord.Notes),
            docDataRecord.LastModifiedBy = documentInput.CreatedBy,
            docDataRecord.LastModifiedOn = GETDATE()
        FROM PurchaseOrderDocuments docDataRecord
        INNER JOIN @Documents documentInput 
            ON docDataRecord.PurchaseOrderId = @PurchaseOrderId 
            AND docDataRecord.DocumentFileName = documentInput.DocumentFileName
        WHERE 
            ISNULL(docDataRecord.DocumentName, '') <> ISNULL(documentInput.DocumentName, '')
            OR ISNULL(docDataRecord.Notes, '') <> ISNULL(documentInput.Notes, '');

        INSERT INTO PurchaseOrderDocuments
        (
            PurchaseOrderId, DocumentName, DocumentFileName, Notes,
            CreatedBy, CreatedOn
        )
        SELECT
            @PurchaseOrderId, DocumentName, DocumentFileName, Notes,
            CreatedBy, GETDATE()
        FROM @Documents newDocItem
        WHERE NOT EXISTS (
            SELECT 1 
            FROM PurchaseOrderDocuments existingDocItem
            WHERE existingDocItem.PurchaseOrderId = @PurchaseOrderId 
              AND existingDocItem.DocumentFileName = newDocItem.DocumentFileName
        );

        SET @IsSuccess = 1;  
        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        SET @IsSuccess = 0;  
        THROW;
    END CATCH
END;
GO


--( IN USE )
CREATE OR ALTER PROCEDURE PurchaseOrderUpsert
(
    @PurchaseOrderId INT,
    @PODate DATE,
    @VendorId INT,
    @VendorContactId INT,
    @OrderNotes NVARCHAR(200) = NULL,
    @ExpectedDeliveryDate DATE = NULL,
    @LKPPurchaseOrderStatusId INT,
    @PaymentTerms NVARCHAR(200) = NULL,
    @InvoiceReceived BIT = 0,
    @CreatedBy INT,
    @LastModifiedBy INT,
    @OrderDetails PurchaseOrderDetailsType READONLY,
    @Documents PurchaseOrderDocumentsType READONLY,
    @IsSuccess BIT OUTPUT
)
AS
/*
***********************************************************************************************
    Date            Modified By     Purpose of Modification
1   06July2025      Sujit Mali      Insert new Purchase Order Id and update the Existing one.
2   07July2025      Sujit Mali      Made Changes to avoid unnecessary LastModified updates.
3   08July2025      Sujit Mali      Set ActualDeliveryDate when status indicates delivery
***********************************************************************************************
*/
BEGIN
    SET NOCOUNT ON;
    SET @IsSuccess = 0;
    BEGIN TRANSACTION;

    BEGIN TRY
        IF (@PurchaseOrderId IS NULL OR @PurchaseOrderId = 0)
        BEGIN
            DECLARE @CurrentYear VARCHAR(4) = CAST(YEAR(GETDATE()) AS VARCHAR);
            DECLARE @NextNumber INT;

            SELECT @NextNumber = ISNULL(MAX(CAST(RIGHT(PoSrNumber, 6) AS INT)), 0) + 1
            FROM PurchaseOrders
            WHERE PoSrNumber LIKE 'IMS-PO-' + @CurrentYear + '%';

            DECLARE @PoSrnNumber VARCHAR(30) =
                'IMS-PO-' + @CurrentYear + '-' + RIGHT('000000' + CAST(@NextNumber AS VARCHAR), 6);

            INSERT INTO PurchaseOrders (
                PODate, PoSrNumber, VendorId, VendorContactId,
                OrderNotes, ExpectedDeliveryDate, LKPPurchaseOrderStatusId,
                PaymentTerms, InvoiceReceived, CreatedBy
            )
            VALUES (
                @PODate, @PoSrnNumber, @VendorId, @VendorContactId,
                @OrderNotes, @ExpectedDeliveryDate, @LKPPurchaseOrderStatusId,
                @PaymentTerms, @InvoiceReceived, @CreatedBy
            );

            SET @PurchaseOrderId = SCOPE_IDENTITY();
        END
        ELSE
        BEGIN
            UPDATE PurchaseOrders
				SET 
					PODate = @PODate,
					VendorId = @VendorId,
					VendorContactId = @VendorContactId,
					OrderNotes = @OrderNotes,
					ExpectedDeliveryDate = @ExpectedDeliveryDate,
					LKPPurchaseOrderStatusId = @LKPPurchaseOrderStatusId,
					PaymentTerms = @PaymentTerms,
					InvoiceReceived = @InvoiceReceived,
					LastModifiedBy = @LastModifiedBy,
					LastModifiedOn = GETDATE()
				WHERE PurchaseOrderId = @PurchaseOrderId;
				IF @LKPPurchaseOrderStatusId IN (3, 4, 7)
				BEGIN
					UPDATE PurchaseOrders
					SET ActualDeliveryDate = ISNULL(ActualDeliveryDate, GETDATE())
					WHERE PurchaseOrderId = @PurchaseOrderId;
				END
        END	


        UPDATE purchaseDetailRecord
        SET 
            purchaseDetailRecord.Quantity = orderInputItem.Quantity,
            purchaseDetailRecord.Price = orderInputItem.Price,
            purchaseDetailRecord.LastModifiedBy = orderInputItem.CreatedBy,
            purchaseDetailRecord.LastModifiedOn = GETDATE()
			FROM PurchaseOrderDetails purchaseDetailRecord
			INNER JOIN @OrderDetails orderInputItem ON purchaseDetailRecord.PurchaseOrderId = @PurchaseOrderId AND purchaseDetailRecord.ProductId = orderInputItem.ProductId
			WHERE 
				ISNULL(purchaseDetailRecord.Quantity, -1) <> ISNULL(orderInputItem.Quantity, -1)
				OR ISNULL(purchaseDetailRecord.Price, -1.0) <> ISNULL(orderInputItem.Price, -1.0);

        INSERT INTO PurchaseOrderDetails
        (
            PurchaseOrderId, ProductId, Quantity, Price,
            CreatedBy, CreatedOn
        )
        SELECT
        @PurchaseOrderId, ProductId, Quantity, Price,
        CreatedBy, GETDATE()
		FROM @OrderDetails newOrderItem
		WHERE NOT EXISTS (
		SELECT 1 
		FROM PurchaseOrderDetails existingOrderItem
		WHERE existingOrderItem.PurchaseOrderId = @PurchaseOrderId 
		AND existingOrderItem.ProductId = newOrderItem.ProductId
		);

 
        UPDATE docDataRecord
        SET 
            docDataRecord.DocumentName = ISNULL(documentInput.DocumentName, docDataRecord.DocumentName),
            docDataRecord.Notes = ISNULL(documentInput.Notes, docDataRecord.Notes),
            docDataRecord.LastModifiedBy = documentInput.CreatedBy,
            docDataRecord.LastModifiedOn = GETDATE()
        FROM PurchaseOrderDocuments docDataRecord
        INNER JOIN @Documents documentInput 
            ON docDataRecord.PurchaseOrderId = @PurchaseOrderId 
            AND docDataRecord.DocumentFileName = documentInput.DocumentFileName
        WHERE 
            ISNULL(docDataRecord.DocumentName, '') <> ISNULL(documentInput.DocumentName, '')
            OR ISNULL(docDataRecord.Notes, '') <> ISNULL(documentInput.Notes, '');

        INSERT INTO PurchaseOrderDocuments
        (
            PurchaseOrderId, DocumentName, DocumentFileName, Notes,
            CreatedBy, CreatedOn
        )
        SELECT
            @PurchaseOrderId, DocumentName, DocumentFileName, Notes,
            CreatedBy, GETDATE()
        FROM @Documents newDocItem
        WHERE NOT EXISTS (
            SELECT 1 
            FROM PurchaseOrderDocuments existingDocItem
            WHERE existingDocItem.PurchaseOrderId = @PurchaseOrderId 
              AND existingDocItem.DocumentFileName = newDocItem.DocumentFileName
        );

        SET @IsSuccess = 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        SET @IsSuccess = 0;
        THROW;
    END CATCH
END;
GO


--##########################################################################################
--##########################################################################################
GO
