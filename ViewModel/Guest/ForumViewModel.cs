using BookingApp.Services.DTO;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace BookingApp.ViewModel.Guest
{
    public class ForumViewModel : BaseViewModel
    {
        private readonly User _currentUser;
        private readonly ForumService _forumService;

        public ObservableCollection<ForumDTO> Forums { get; set; }

        public ICommand StartNewForumCommand { get; }
        public ICommand OpenDrawerCommand { get; }

        public event Action DrawerRequested;
        public event Action StartNewForumRequested;

        public ForumViewModel(User user, ForumService forumService)
        {
            _currentUser = user;
            _forumService = forumService;

            Forums = new ObservableCollection<ForumDTO>(_forumService.GetAll());

            StartNewForumCommand = new RelayCommand<object?>(_ => StartNewForumRequested?.Invoke());
            OpenDrawerCommand = new RelayCommand<object?>(_ => DrawerRequested?.Invoke());
        }

        public void RefreshForums()
        {
            Forums.Clear();
            foreach (var forum in _forumService.GetAll())
            {
                Forums.Add(forum);
            }
        }
    }
}
