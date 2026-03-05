using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Services;
using FlightBooking.Commands;
using System;

namespace FlightBooking.ViewModels
{
    public class AddFlightViewModel : BaseViewModel
    {
        private readonly IFlightService _service;

        private readonly MainViewModel _mainViewModel;

        public string Airline { get; set; }

        public string Destination { get; set; }

        public DateTime DepartureTime { get; set; } = DateTime.Now;

        public decimal Price { get; set; }

        public RelayCommand SaveCommand { get; }

        public RelayCommand BackCommand { get; }

        public AddFlightViewModel(IFlightService service, MainViewModel mainViewModel)
        {
            _service = service;

            _mainViewModel = mainViewModel;

            SaveCommand = new RelayCommand(_ => Save());

            BackCommand = new RelayCommand(_ => _mainViewModel.OpenHomeCommand.Execute(null));
        }

        private void Save()
        {
            var flight = new Flight
            {
                Airline = Airline,
                Destination = Destination,
                DepartureTime = DepartureTime,
                Price = Price
            };

            _service.CreateFlight(flight);

            _mainViewModel.OpenHomeCommand.Execute(null);
        }
    }
}