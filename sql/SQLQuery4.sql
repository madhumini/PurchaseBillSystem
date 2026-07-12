CREATE TABLE Purchase_Bill_Header
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    Bill_No VARCHAR(50),

    Location_Id INT NOT NULL,

    Created_By VARCHAR(100),

    Created_Date DATETIME DEFAULT GETDATE(),


    CONSTRAINT FK_Bill_Location
    FOREIGN KEY(Location_Id)
    REFERENCES Location_Details(Id)

);

GO