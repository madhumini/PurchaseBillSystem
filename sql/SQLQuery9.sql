CREATE PROCEDURE SP_GetPurchaseSummary

AS

BEGIN


SELECT


COUNT(*) AS Total_Items,


SUM(Quantity) AS Total_Quantity,


SUM(Total_Cost) AS Total_Cost,


SUM(Total_Selling) AS Total_Selling


FROM Purchase_Bill_Detail;


END

GO