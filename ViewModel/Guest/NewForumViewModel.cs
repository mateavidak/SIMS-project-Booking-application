using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Guest
{
    public class NewForumViewModel : BaseViewModel
    {
        private readonly User _currentUser;
        private readonly ForumService _forumService;

        public string Location { get; set; }
        public string Comment { get; set; }

        public ICommand PostCommand { get; }
        public ICommand GoBackCommand { get; }
        public event Action GoBackRequested;

        public NewForumViewModel(User user, ForumService forumService)
        {
            _currentUser = user;
            _forumService = forumService;

            PostCommand = new RelayCommand<object?>(_ => Post());
            GoBackCommand = new RelayCommand<object?>(_ => GoBackRequested?.Invoke());
        }

        private void Post()
        {
            if (string.IsNullOrWhiteSpace(Location) || string.IsNullOrWhiteSpace(Comment))
            {
                MessageBox.Show("Please fill in both fields.");
                return;
            }

            _forumService.Create(Location, Comment, _currentUser.Username);

            MessageBox.Show($"Forum opened for {Location}!");
            GoBackRequested?.Invoke();
        }
    }
}
