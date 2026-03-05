CREATE PROCEDURE [dbo].[SearchFlight]
	@Keyword NVARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Flights
    WHERE Airline LIKE '%' + @Keyword + '%'
       OR Destination LIKE '%' + @Keyword + '%'
END