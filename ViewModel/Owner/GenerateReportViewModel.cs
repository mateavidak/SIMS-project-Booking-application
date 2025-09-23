using BookingApp.Services;
using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.ViewModel.Guide;

namespace BookingApp.ViewModel.Owner
{
    public class GenerateReportViewModel : INotifyPropertyChanged
    {
        private readonly int _ownerId;
        private readonly ReservationReschedulingRequestService _reschedulingService;
        private readonly MainWindowViewModel _mainVm;

        private DateTime _startDate = DateTime.Now.AddMonths(-1);
        public DateTime StartDate
        {
            get => _startDate;
            set
            {
                if (value == _startDate) return;
                _startDate = value;
                OnPropertyChanged();
                UpdateCanGenerate();
            }
        }

        private DateTime _endDate = DateTime.Now;
        public DateTime EndDate
        {
            get => _endDate;
            set
            {
                if (value == _endDate) return;
                _endDate = value;
                OnPropertyChanged();
                UpdateCanGenerate();
            }
        }

        private string _infoLabel = "PDF report: All reservation rescheduling requests within the selected date range.";
        public string InfoLabel
        {
            get => _infoLabel;
            set { if (value != _infoLabel) { _infoLabel = value; OnPropertyChanged(); } }
        }

        private bool _canGenerate;
        public bool CanGenerate
        {
            get => _canGenerate;
            private set
            {
                if (value == _canGenerate) return;
                _canGenerate = value;
                OnPropertyChanged();
                _generateReportCommand?.RaiseCanExecuteChanged();
            }
        }

        private readonly RelayCommand _generateReportCommand;
        public ICommand GenerateReportCommand => _generateReportCommand;

        public ICommand CancelCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string p = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));

        public GenerateReportViewModel(int ownerId,
                                       ReservationReschedulingRequestService service,
                                       MainWindowViewModel mainVm)
        {
            _ownerId = ownerId;
            _reschedulingService = service ?? throw new ArgumentNullException(nameof(service));
            _mainVm = mainVm ?? throw new ArgumentNullException(nameof(mainVm));

            _generateReportCommand = new RelayCommand(GenerateReport, () => CanGenerate);
            CancelCommand = new RelayCommand(Cancel);

            UpdateCanGenerate();
        }

        private void UpdateCanGenerate()
        {
            CanGenerate = StartDate.Date <= EndDate.Date;
        }

        private void GenerateReport()
        {
            try
            {
                var requests = _reschedulingService
                                .GetRequestsForOwner(_ownerId)
                                .Where(r => r.CreatedAt.Date >= StartDate.Date && r.CreatedAt.Date <= EndDate.Date)
                                .Select(r => new ReservationReschedulingRequestDTO
                                {
                                    Id = r.Id,
                                    ReservationId = r.Reservation.Id,
                                    GuestUsername = r.Reservation.Guest.Username,
                                    AccommodationName = r.Reservation.Accommodation.Name,
                                    StartDate = r.Reservation.StartDate,
                                    EndDate = r.Reservation.EndDate,
                                    NewStartDate = r.NewStartDate,
                                    NewEndDate = r.NewEndDate,
                                    Status = r.Status,
                                    Availability = _reschedulingService.CheckAvailability(r)
                                })
                                .ToList();

                var pdfPath = PdfReportGenerator.GenerateReschedulingReport(requests, StartDate, EndDate);


                if (string.IsNullOrWhiteSpace(pdfPath) || !System.IO.File.Exists(pdfPath))
                {
                    MessageBox.Show("Report generation failed.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                MessageBox.Show($"Report generated:\n{pdfPath}", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = pdfPath,
                    UseShellExecute = true
                });

                _mainVm.CurrentView = new ReservationReschedulingViewModel(_ownerId, _reschedulingService, _mainVm);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error while generating report: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel()
        {
            _mainVm.CurrentView = new ReservationReschedulingViewModel(_ownerId, _reschedulingService, _mainVm);
        }
    }
}