using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.Domain.Models;
using BookingApp.Services;

namespace BookingApp.ViewModel.Owner
{
    public class NotificationsViewModel : INotifyPropertyChanged
    {
        private readonly NotificationService _notificationService;
        private readonly int _ownerId;

        public ObservableCollection<Notification> Notifications { get; }
        public ICommand CloseCommand { get; }

        public NotificationsViewModel(NotificationService notificationService, int ownerId, ICommand closeCommand)
        {
            _notificationService = notificationService;
            _ownerId = ownerId;
            CloseCommand = closeCommand;

            Notifications = new ObservableCollection<Notification>(
                _notificationService.GetNotificationsForOwner(ownerId)
            );
        }

        public void Refresh()
        {
            Notifications.Clear();
            foreach (var n in _notificationService.GetNotificationsForOwner(_ownerId))
                Notifications.Add(n);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }

}
