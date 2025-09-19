using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Services.DTO;

namespace BookingApp.ViewModel.Guide
{
    public class CancelTourViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TourStartTimeDTO> StartTimes { get; }

        private TourStartTimeDTO _selectedStart;
        public TourStartTimeDTO SelectedStart
        {
            get => _selectedStart;
            set
            {
                if (_selectedStart != value)
                {
                    _selectedStart = value;
                    OnPropertyChanged();
                    (CancelCommand as RelayCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        public ICommand CancelCommand { get; }
        public ICommand CloseCommand { get; }

        public event Action<bool?> RequestClose;

        public CancelTourViewModel(System.Collections.Generic.IEnumerable<TourStartTimeDTO> startTimes)
        {
            StartTimes = new ObservableCollection<TourStartTimeDTO>(startTimes ?? Array.Empty<TourStartTimeDTO>());
            CancelCommand = new RelayCommand(_ => ExecuteCancel(), CanCancel);
            CloseCommand = new RelayCommand(_ => RequestClose?.Invoke(false));
        }

        private bool CanCancel(object _)
        {
            if (SelectedStart == null) return false;

            var diff = SelectedStart.DateStart - DateTime.Now;
            return diff >= TimeSpan.FromHours(48);
        }

        private void ExecuteCancel()
        {
            if (SelectedStart == null)
            {
                MessageBox.Show("Please select a start date.");
                return;
            }

            RequestClose?.Invoke(true);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}
