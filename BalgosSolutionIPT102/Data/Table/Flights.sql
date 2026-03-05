CREATE TABLE [dbo].[Flights]
(
    FlightId INT IDENTITY(1,1) PRIMARY KEY,
    Airline NVARCHAR(100) NOT NULL,
    Destination NVARCHAR(100) NOT NULL,
    DepartureTime DATETIME NOT NULL,
    Price DECIMAL(10,2) NOT NULL
);