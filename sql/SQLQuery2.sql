CREATE TABLE Location_Details
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    Location_Code VARCHAR(50) NOT NULL,

    Location_Name VARCHAR(100) NOT NULL,

    Created_Date DATETIME DEFAULT GETDATE()
);

GO