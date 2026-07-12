CREATE TYPE PurchaseItemsType AS TABLE

(

Item_Name VARCHAR(100),

Batch VARCHAR(100),

Standard_Cost DECIMAL(18,2),

Standard_Price DECIMAL(18,2),

Quantity INT,

Discount_Percentage DECIMAL(5,2),

Total_Cost DECIMAL(18,2),

Total_Selling DECIMAL(18,2)

);

GO