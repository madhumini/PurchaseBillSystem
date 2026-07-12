CREATE OR ALTER PROCEDURE SP_SaveLocations
(
    @Data NVARCHAR(MAX)
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Location_Details
    (
        Location_Code,
        Location_Name,
        Created_Date
    )
    SELECT
        Location_Code,
        Location_Name,
        GETDATE()
    FROM OPENJSON(@Data, '$.User_Locations')
    WITH
    (
        Location_Code NVARCHAR(50) '$.Location_Code',
        Location_Name NVARCHAR(100) '$.Location_Name'
    );
END