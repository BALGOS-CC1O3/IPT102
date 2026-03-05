using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace Domain.Models
{
    public class Flight
    {
        public int FlightId { get; set; }

        public string Airline { get; set; }

        public string Destination { get; set; }

        public DateTime DepartureTime { get; set; }

        public decimal Price { get; set; }
    }
}
