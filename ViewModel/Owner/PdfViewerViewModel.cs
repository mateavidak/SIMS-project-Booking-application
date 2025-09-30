using BookingApp.Services;
using BookingApp.ViewModel.Guide;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BookingApp.ViewModel.Owner
{
    public class PdfViewerViewModel
    {
        private readonly MainWindowViewModel _mainVm;
        private readonly int _ownerId;
        private readonly ReservationReschedulingRequestService _service;

        public string PdfPath { get; }

        public ICommand CloseCommand { get; }

        public PdfViewerViewModel(string pdfPath, MainWindowViewModel mainVm, int ownerId, ReservationReschedulingRequestService service)
        {
            PdfPath = pdfPath;
            _mainVm = mainVm;
            _ownerId = ownerId;
            _service = service;

            CloseCommand = new RelayCommand(_ =>
            {
                _mainVm.CurrentView = new ReservationReschedulingViewModel(_ownerId, _service, _mainVm);
            });
        }
    }
}
