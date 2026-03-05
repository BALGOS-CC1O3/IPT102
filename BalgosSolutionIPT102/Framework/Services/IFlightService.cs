using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using System.Collections.Generic;

namespace Framework.Services
{
    public interface IFlightService
    {
        IEnumerable<Flight> GetFlights();

        IEnumerable<Flight> SearchFlights(string keyword);

        void CreateFlight(Flight flight);

        void EditFlight(Flight flight);

        void RemoveFlight(int id);
    }
}
