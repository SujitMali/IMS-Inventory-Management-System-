CREATE TABLE UserInfo
(
	UserID INT IDENTITY(1,1) PRIMARY KEY,
	FirstName VARCHAR(50) NOT NULL,
	LastName VARCHAR(50) NOT NULL,
	Email VARCHAR(50) NOT NULL UNIQUE,
	Mobile VARCHAR(10) UNIQUE,
	IsActive BIT DEFAULT 1,
	CreatedBy INT NOT NULL,
	CreatedOn DATETIME DEFAULT GETDATE() NOT NULL,
	LastModifiedBy INT NULL,
	LastModifiedOn DATETIME NULL
);
Go

--############################################################################################################

INSERT INTO UserInfo 
(FirstName, LastName, Email, Mobile, IsActive, CreatedBy)
VALUES 
('Sujit', 'Mali', 'malisujit393@gmail.com', '9309101970', 1, 1);
GO

--############################################################################################################