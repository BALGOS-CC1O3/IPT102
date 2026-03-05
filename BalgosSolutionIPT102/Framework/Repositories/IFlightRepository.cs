using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using System.Collections.Generic;

namespace Framework.Repositories
{
    public interface IFlightRepository
    {
        IEnumerable<Flight> GetAll();
        IEnumerable<Flight> Search(string keyword);
        void Add(Flight flight);
        void Update(Flight flight);
        void Delete(int id);
    }
}
