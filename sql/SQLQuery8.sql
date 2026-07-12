CREATE PROCEDURE SP_SavePurchaseBill

(
    @Location_Id INT,

    @Created_By VARCHAR(100),

    @Items PurchaseItemsType READONLY
)

AS

BEGIN


DECLARE @HeaderId INT;



INSERT INTO Purchase_Bill_Header
(
 Location_Id,
 Created_By
)

VALUES
(
 @Location_Id,
 @Created_By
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

FROM @Items;



END

GO