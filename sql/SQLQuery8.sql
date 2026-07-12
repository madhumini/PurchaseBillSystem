USE [PurchaseBillDB]
GO
/****** Object:  StoredProcedure [dbo].[SP_SavePurchaseBill]    Script Date: 13/07/2026 02:02:22 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER   PROCEDURE [dbo].[SP_SavePurchaseBill]
(
    @Location_Id INT,

    @Created_By VARCHAR(100),

    @Items NVARCHAR(MAX)
)
AS
BEGIN

    SET NOCOUNT ON;


    DECLARE @HeaderId INT;


    INSERT INTO Purchase_Bill_Header
    (
        Location_Id,
        Created_By,
        Created_Date
    )
    VALUES
    (
        @Location_Id,
        @Created_By,
        GETDATE()
    );


    SET @HeaderId = SCOPE_IDENTITY();



    INSERT INTO Purchase_Bill_Detail
    (
        Header_Id,
        Item_Name,
        Batch,
        Standard_Cost,
        Standard_Price,
        Quantity,
        Discount_Percentage,
        Total_Cost,
        Total_Selling
    )

    SELECT

        @HeaderId,

        Item_Name,

        Batch,

        Standard_Cost,

        Standard_Price,

        Quantity,

        Discount_Percentage,

        Total_Cost,

        Total_Selling

    FROM OPENJSON(@Items)

    WITH
    (
        Item_Name VARCHAR(100) '$.ItemName',

        Batch VARCHAR(100) '$.Batch',

        Standard_Cost DECIMAL(18,2) '$.StandardCost',

        Standard_Price DECIMAL(18,2) '$.StandardPrice',

        Quantity INT '$.Quantity',

        Discount_Percentage DECIMAL(5,2) '$.Discount',

        Total_Cost DECIMAL(18,2) '$.TotalCost',

        Total_Selling DECIMAL(18,2) '$.TotalSelling'
    );

END
