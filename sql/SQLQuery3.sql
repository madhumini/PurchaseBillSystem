CREATE TABLE Purchase_Bill_Detail
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    Header_Id INT NOT NULL,


    Item_Name VARCHAR(100) NOT NULL,


    Batch VARCHAR(100),


    Standard_Cost DECIMAL(18,2),


    Standard_Price DECIMAL(18,2),


    Quantity INT,


    Discount_Percentage DECIMAL(5,2),


    Total_Cost DECIMAL(18,2),


    Total_Selling DECIMAL(18,2),


    Created_Date DATETIME DEFAULT GETDATE(),



    CONSTRAINT FK_Detail_Header
    FOREIGN KEY(Header_Id)
    REFERENCES Purchase_Bill_Header(Id)

);

GO