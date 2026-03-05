using Domain.Models;
using FlightBooking.Commands;
using Framework.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace FlightBooking.ViewModels
{
    public class HomeFlightViewModel : BaseViewModel
    {
        private readonly IFlightService _service;

        private readonly MainViewModel _mainViewModel;

        public ObservableCollection<Flight> Flights { get; set; }

        public Flight SelectedFlight { get; set; }

        public string SearchText { get; set; }

        public RelayCommand SearchCommand { get; }

        public RelayCommand DeleteCommand { get; }

        public RelayCommand UpdateCommand { get; }

        public RelayCommand OpenAddFlightCommand { get; }

        public HomeFlightViewModel(IFlightService service, MainViewModel mainViewModel)
        {
            _service = service;

            _mainViewModel = mainViewModel;

            Flights = new ObservableCollection<Flight>(_service.GetFlights());

            SearchCommand = new RelayCommand(_ => Search());

            DeleteCommand = new RelayCommand(_ => Delete());

            UpdateCommand = new RelayCommand(_ => Update());

            OpenAddFlightCommand = new RelayCommand(_ =>
                _mainViewModel.OpenAddFlightCommand.Execute(null));
        }

        private void Search()
        {
            var result = _service.SearchFlights(SearchText);

            Flights.Clear();

            foreach (var flight in result)
                Flights.Add(flight);
        }

        private void Delete()
        {
            if (SelectedFlight == null) return;

            _service.RemoveFlight(SelectedFlight.FlightId);

            Flights.Remove(SelectedFlight);
        }

        private void Update()
        {
            if (SelectedFlight == null) return;

            _service.EditFlight(SelectedFlight);
        }
    }
}