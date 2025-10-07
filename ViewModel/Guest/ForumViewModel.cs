using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.View.Guest;
using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace BookingApp.ViewModel.Guest
{
    public class ForumViewModel : BaseViewModel
    {
        private readonly User _currentUser;
        private readonly ForumService _forumService;

        public ObservableCollection<ForumDTO> Forums { get; set; }

        private string _searchQuery;
        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                _searchQuery = value;
                OnPropertyChanged();
            }
        }

        public ICommand StartNewForumCommand { get; }
        public ICommand OpenDrawerCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand OpenForumCommand { get; }
        public ICommand OpenTutorialCommand { get; }


        public event Action DrawerRequested;
        public event Action StartNewForumRequested;

        public ForumViewModel(User user, ForumService forumService)
        {
            _currentUser = user;
            _forumService = forumService;

            Forums = new ObservableCollection<ForumDTO>(_forumService.GetAll());

            StartNewForumCommand = new RelayCommand<object?>(_ => StartNewForumRequested?.Invoke());
            OpenDrawerCommand = new RelayCommand<object?>(_ => DrawerRequested?.Invoke());
            SearchCommand = new RelayCommand<object?>(_ => Search());
            OpenForumCommand = new RelayCommand<object?>(OpenForum);
            OpenTutorialCommand = new RelayCommand<object?>(_ => OpenTutorial());

        }

        private void OpenTutorial()
        {
            var tutorialPage = new BookingApp.View.Guest.TutorialPage("../../../Resources/Videos/ThirdTutorial1.mp4");
            var mainFrame = ((MobileAppWindow)System.Windows.Application.Current.MainWindow).MainFrame;
            mainFrame.Navigate(tutorialPage);
        }

        private void Search()
        {
            var mainFrame = ((MobileAppWindow)System.Windows.Application.Current.MainWindow).MainFrame;
            mainFrame.Navigate(new SearchForumsPage(SearchQuery, _forumService, _currentUser));

        }
        private void OpenForum(object? param)
        {
            if (param is not int forumId) return;
            var frame = ((MobileAppWindow)System.Windows.Application.Current.MainWindow).MainFrame;
            frame.Navigate(new ForumDetailsPage(forumId, _forumService, _currentUser));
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
