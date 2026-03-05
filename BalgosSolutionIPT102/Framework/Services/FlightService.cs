using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Repositories;
using System.Collections.Generic;

namespace Framework.Services
{
    public class FlightService : IFlightService
    {
        private readonly IFlightRepository _repository;

        public FlightService(IFlightRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Flight> GetFlights()
            => _repository.GetAll();

        public IEnumerable<Flight> SearchFlights(string keyword)
            => _repository.Search(keyword);

        public void CreateFlight(Flight flight)
        {
            if (string.IsNullOrWhiteSpace(flight.Airline))
                throw new System.Exception("Airline is required");

            _repository.Add(flight);
        }

        public void EditFlight(Flight flight)
            => _repository.Update(flight);

        public void RemoveFlight(int id)
            => _repository.Delete(id);
    }
}