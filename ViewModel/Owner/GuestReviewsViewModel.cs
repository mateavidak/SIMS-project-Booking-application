using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Services;
using BookingApp.Services.DTO;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.ViewModel.Guide;

namespace BookingApp.ViewModel.Owner
{
    public class GuestReviewsViewModel : INotifyPropertyChanged
    {
        private readonly GuestReviewService _guestReviewService;
        private readonly int _ownerId;

        public ObservableCollection<GuestReviewDTO> Reviews { get; set; }

        public ICommand NextImageCommand { get; }
        public ICommand PreviousImageCommand { get; }
        public ICommand ShowChartsCommand { get; }

        public GuestReviewsViewModel(int ownerId, GuestReviewService guestReviewService, Action showChartsAction)
        {
            _ownerId = ownerId;
            _guestReviewService = guestReviewService;

            LoadReviews();

            NextImageCommand = new RelayCommand(NextImage);
            PreviousImageCommand = new RelayCommand(PreviousImage);

            ShowChartsCommand = new RelayCommand(_ => showChartsAction());
        }

        private void LoadReviews()
        {
            Reviews = new ObservableCollection<GuestReviewDTO>(
                _guestReviewService.GetReviewsForOwner(_ownerId)
            );
            OnPropertyChanged(nameof(Reviews));
        }

        private void NextImage(object parameter)
        {
            if (parameter is GuestReviewDTO dto && dto.Images?.Count > 0)
            {
                dto.CurrentImageIndex = (dto.CurrentImageIndex + 1) % dto.Images.Count;
            }
        }

        private void PreviousImage(object parameter)
        {
            if (parameter is GuestReviewDTO dto && dto.Images?.Count > 0)
            {
                dto.CurrentImageIndex = (dto.CurrentImageIndex - 1 + dto.Images.Count) % dto.Images.Count;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}