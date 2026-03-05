CREATE PROCEDURE [dbo].[UpdateFlight]
	@FlightId INT,
    @Airline NVARCHAR(100),
    @Destination NVARCHAR(100),
    @DepartureTime DATETIME,
    @Price DECIMAL(10,2)
AS
BEGIN
    UPDATE Flights
    SET Airline = @Airline,
        Destination = @Destination,
        DepartureTime = @DepartureTime,
        Price = @Price
    WHERE FlightId = @FlightId
END