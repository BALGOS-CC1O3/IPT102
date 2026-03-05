using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlightBooking.Commands;
using Framework.Services;

namespace FlightBooking.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentView;

        public BaseViewModel CurrentView
        {
            get => _currentView;

            set
            {
                _currentView = value;

                OnPropertyChanged();
            }
        }

        public RelayCommand OpenHomeCommand { get; }

        public RelayCommand OpenAddFlightCommand { get; }

        private readonly IFlightService _flightService;

        public MainViewModel(IFlightService flightService)
        {
            _flightService = flightService;

            OpenHomeCommand = new RelayCommand(_ => OpenHome());

            OpenAddFlightCommand = new RelayCommand(_ => OpenAddFlight());

            OpenHome();
        }

        private void OpenHome()
        {
            CurrentView = new HomeFlightViewModel(_flightService, this);
        }

        private void OpenAddFlight()
        {
            CurrentView = new AddFlightViewModel(_flightService, this);
        }
    }
}
