using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guide;

namespace BookingApp.ViewModel.Owner
{
    public class NotificationsViewModel
    {
        public ObservableCollection<Notification> Notifications { get; }
        public ICommand CloseCommand { get; }

        public NotificationsViewModel(ObservableCollection<Notification> notifications, ICommand closeCommand)
        {
            Notifications = notifications;
            CloseCommand = closeCommand;
        }
    }
}