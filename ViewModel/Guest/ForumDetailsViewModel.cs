using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Guest
{
    public class ForumDetailsViewModel : BaseViewModel
    {
        private readonly ForumService _forumService;
        private readonly User _currentUser;
        private readonly int _forumId;

        public string LocationTitle { get; private set; } = "";
        public string Creator { get; private set; } = "";
        public bool IsClosed { get; private set; }
        public string FirstComment { get; private set; } = "";

        public ObservableCollection<ForumCommentDTO> Comments { get; } = new();

        private string _newComment = "";
        public string NewComment
        {
            get => _newComment;
            set { _newComment = value; OnPropertyChanged(); }
        }

        public ICommand PostCommentCommand { get; }
        public ICommand GoBackCommand { get; }
        public ICommand OpenDrawerCommand { get; }
        public ICommand CloseForumCommand { get; }

        public event Action GoBackRequested;
        public event Action DrawerRequested;

        public bool ShowCloseButton => _currentUser.Username == Creator;

        public ForumDetailsViewModel(int forumId, ForumService forumService, User currentUser)
        {
            _forumService = forumService;
            _currentUser = currentUser;
            _forumId = forumId;

            Load();

            PostCommentCommand = new RelayCommand<object?>(_ => PostComment(), _ => !IsClosed);
            GoBackCommand = new RelayCommand<object?>(_ => GoBackRequested?.Invoke());
            OpenDrawerCommand = new RelayCommand<object?>(_ => DrawerRequested?.Invoke());
            CloseForumCommand = new RelayCommand<object?>(_ => CloseForum(), _ => ShowCloseButton && !IsClosed);
        }

        private void Load()
        {
            Comments.Clear();

            ForumDetailsDTO dto = _forumService.GetForumDetails(_forumId);
            if (dto == null) return;

            LocationTitle = dto.LocationName;
            Creator = dto.Creator;
            IsClosed = dto.IsClosed;
            FirstComment = dto.Title;

            OnPropertyChanged(nameof(LocationTitle));
            OnPropertyChanged(nameof(Creator));
            OnPropertyChanged(nameof(IsClosed));
            OnPropertyChanged(nameof(ShowCloseButton));
            OnPropertyChanged(nameof(FirstComment));


            if (dto.Comments.Any())
            {
                foreach (var c in dto.Comments)
                    Comments.Add(c);

            }
        }
        private void PostComment()
        {
            if (string.IsNullOrWhiteSpace(NewComment))
            {
                MessageBox.Show("Please enter a comment.", "Warning",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to post this comment?",
                "Confirm Comment",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            bool hasVisited = _forumService.UserHasVisitedLocation(_currentUser.Id, _forumId);

            _forumService.AddComment(
                _forumId,
                _currentUser.Id,
                _currentUser.Username,
                false,
                hasVisited,
                NewComment.Trim()
            );

            NewComment = "";
            OnPropertyChanged(nameof(NewComment));
            Load();
        }

        private void CloseForum()
        {
            var result = MessageBox.Show(
                "Are you sure you want to close this forum? Once closed, no more comments can be added.",
                "Confirm Close Forum",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            _forumService.CloseForum(_forumId);
            IsClosed = true;
            OnPropertyChanged(nameof(IsClosed));
        }
    }
}