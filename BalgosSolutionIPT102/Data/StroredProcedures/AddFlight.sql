CREATE PROCEDURE [dbo].[AddFlight]
	@Airline NVARCHAR(100),
    @Destination NVARCHAR(100),
    @DepartureTime DATETIME,
    @Price DECIMAL(10,2)
AS
BEGIN
    INSERT INTO Flights (Airline, Destination, DepartureTime, Price)
    VALUES (@Airline, @Destination, @DepartureTime, @Price)
END