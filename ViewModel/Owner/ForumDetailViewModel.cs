using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.ViewModel.Guide;
using BookingApp.Services;
using BookingApp.Services.DTO;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows;

namespace BookingApp.ViewModel.Owner
{
    public class ForumDetailViewModel //: INotifyPropertyChanged
    {/*
        private readonly ForumService _forumService;
        private readonly int _currentUserId;
        private readonly bool _currentUserIsOwner;
        private readonly string _currentUsername;

        public ForumDTO Forum { get; private set; }
        public ObservableCollection<ForumCommentDTO> Comments { get; } = new();

        private string _newCommentText;
        public string NewCommentText
        {
            get => _newCommentText;
            set { _newCommentText = value; OnPropertyChanged(); }
        }
        private bool _canComment;
        public bool CanComment
        {
            get => _canComment;
            set
            {
                _canComment = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CannotComment));
            }
        }
        private bool _canReport;
        public bool CanReport
        {
            get => _canReport;
            set
            {
                _canReport = value;
                OnPropertyChanged();
            }
        }

        public bool CannotComment => !CanComment;

        public ICommand AddCommentCommand { get; }
        public ICommand ReportCommentCommand { get; }
        public ICommand CloseCommand { get; }

        public ForumDetailViewModel(
            ForumService forumService,
            int forumId,
            int currentUserId,
            bool isOwner,
            string currentUsername,
            Action onClose)
        {
            _forumService = forumService;
            _currentUserId = currentUserId;
            _currentUserIsOwner = isOwner;
            _currentUsername = currentUsername;

            Forum = _forumService.OpenForumAndNotifyOwners(forumId);

            if (isOwner)
            {
                CanComment = _forumService.OwnerHasAccommodationAtLocation(currentUserId, Forum.LocationId);
                CanReport = CanComment;
            }
            else
            {
                CanComment = true;
                CanReport = false;
            }

            Reload();

            AddCommentCommand = new RelayCommand(_ =>
            {
                if (!CanComment)
                {
                    MessageBox.Show("You cannot comment because you don't have an accommodation at this location.",
                        "Not allowed", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(NewCommentText))
                {
                    MessageBox.Show("You must enter a comment before posting.",
                        "Empty comment", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                bool hasVisited = !_currentUserIsOwner;
                var result = _forumService.AddComment(Forum.Id, _currentUserId, _currentUsername, _currentUserIsOwner, hasVisited, NewCommentText);

                if (result != null)
                {
                    MessageBox.Show("Comment posted successfully!",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    NewCommentText = "";
                    Reload();
                }
                else
                {
                    MessageBox.Show("Your comment could not be posted.",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            });

            ReportCommentCommand = new RelayCommand(arg =>
            {
                if (arg is ForumCommentDTO c)
                {
                    try
                    {
                        _forumService.ReportGuestComment(_currentUserId, Forum.Id, c.Id);
                        Reload();
                    }
                    catch (InvalidOperationException ex)
                    {
                        MessageBox.Show(ex.Message, "Report not allowed",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }, _ => _currentUserIsOwner);

            CloseCommand = new RelayCommand(_ => onClose?.Invoke());
        }

        private void Reload()
        {
            Comments.Clear();
            var details = _forumService.GetDetails(Forum.Id);

            Forum = details.forum;
            foreach (var c in details.comments)
                Comments.Add(c);

            OnPropertyChanged(nameof(Forum));
            OnPropertyChanged(nameof(CanComment));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string p = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));*/
    }
}
