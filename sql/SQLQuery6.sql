CREATE PROCEDURE SP_GetLocations

AS

BEGIN

SELECT

Id,

Location_Code,

Location_Name

FROM Location_Details;


END

GO