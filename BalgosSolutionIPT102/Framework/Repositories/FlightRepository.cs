using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Domain.Models;
using Framework.Data;
using System.Collections.Generic;
using System.Data;

namespace Framework.Repositories
{
    public class FlightRepository : IFlightRepository
    {
        private readonly AppDbContext _context;

        public FlightRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Flight> GetAll()
        {
            using var connection = _context.CreateConnection();

            return connection.Query<Flight>(
                "GetAllFlights",
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<Flight> Search(string keyword)
        {
            using var connection = _context.CreateConnection();

            return connection.Query<Flight>(
                "SearchFlight",
                new { Keyword = keyword },
                commandType: CommandType.StoredProcedure);
        }

        public void Add(Flight flight)
        {
            using var connection = _context.CreateConnection();

            connection.Execute(
                "AddFlight",
                new
                {
                    flight.Airline,
                    flight.Destination,
                    flight.DepartureTime,
                    flight.Price
                },
                commandType: CommandType.StoredProcedure);
        }

        public void Update(Flight flight)
        {
            using var connection = _context.CreateConnection();

            connection.Execute(
                "UpdateFlight",
                flight,
                commandType: CommandType.StoredProcedure);
        }

        public void Delete(int id)
        {
            using var connection = _context.CreateConnection();

            connection.Execute(
                "DeleteFlight",
                new { FlightId = id },
                commandType: CommandType.StoredProcedure);
        }
    }
}
