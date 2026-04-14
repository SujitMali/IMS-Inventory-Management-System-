CREATE TABLE UserCredentials
(
	UserCredentialid INT PRIMARY KEY IDENTITY(1,1),
	UserId INT NOT NULL REFERENCES UserInfo(UserId),
	UserName VARCHAR(20) UNIQUE NOT NULL,
	PrimaryPassword VARCHAR(MAX) NOT NULL,
	SecondaryPassword VARCHAR(MAX) NULL,
	CreatedBy INT NOT NULL REFERENCES UserInfo(UserId),
	CreatedOn DATETIME DEFAULT GETDATE(),
	LastModifiedBy INT NULL REFERENCES UserInfo(UserId),
	LastModifiedOn DATETIME NULL
);
GO


--##########################################################################################
--##########################################################################################
GO

--( In Use)
CREATE OR ALTER PROCEDURE UserInfoUserCredentialsInsert
	@FirstName VARCHAR(50),
	@LastName VARCHAR(50),
	@Email VARCHAR(50),
	@Mobile VARCHAR(10),
	@IsActive BIT = 1,
    @CreatedBy INT,
	@UserName VARCHAR(20),
    @PrimaryPassword VARCHAR(MAX)
AS
/*
***********************************************************************************************
    Date            Modified By     Purpose of Modification
1   26Jun2025       Sujit Mali      Inserts User Info and User Credentials at once in Database.
***********************************************************************************************
*/
BEGIN
	SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO UserInfo (FirstName, LastName, Email, Mobile, IsActive, CreatedBy, CreatedOn)
        VALUES (@FirstName, @LastName, @Email, @Mobile, @IsActive, @CreatedBy, GETDATE());

        DECLARE @NewUserID INT = SCOPE_IDENTITY();

        INSERT INTO UserCredentials (UserId, UserName, PrimaryPassword, CreatedBy, CreatedOn)
        VALUES (@NewUserID, @UserName, @PrimaryPassword, @CreatedBy, GETDATE());

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
		 DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;

    SELECT 
        @ErrorMessage = ERROR_MESSAGE(),
        @ErrorSeverity = ERROR_SEVERITY(),
        @ErrorState = ERROR_STATE();

    RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END
GO

--( In Use)
CREATE OR ALTER PROCEDURE UserCredentialUpdateSecondaryPassword
    @UserId INT,
    @SecondaryPassword VARCHAR(MAX)
AS
/*
***********************************************************************************************
	Date            Modified By		 Purpose of Modification
1   27-Jun-2025     Sujit Mali       Update SecondaryPassword by UserId
***********************************************************************************************
*/
BEGIN
    
    UPDATE UserCredentials
    SET SecondaryPassword = @SecondaryPassword
    WHERE UserId = @UserId;
END
GO

--( In Use)
CREATE OR ALTER PROCEDURE UserInfoUserCredentialsGetDetailsByUserName 
    @UserName VARCHAR(50)
AS
/*
**************************************************************************************************
    Date            Modified By     Purpose of Modification
1   27Jun2025       Sujit Mali      Fetch user info by Username from User Credential and UserInfo
**************************************************************************************************
*/
BEGIN
    SELECT 
        uc.UserId,
        uc.PrimaryPassword,
        uc.SecondaryPassword,
        ui.FirstName,
        ui.LastName,
        ui.Email,
        ui.Mobile,
        ui.IsActive,
        ui.CreatedOn,
        ui.LastModifiedOn
    FROM 
        UserCredentials uc
    INNER JOIN 
        UserInfo ui ON uc.UserId = ui.UserID
    WHERE 
        uc.UserName = @UserName
		AND ui.IsActive = 1;
END
GO



--##########################################################################################
--##########################################################################################
GO
