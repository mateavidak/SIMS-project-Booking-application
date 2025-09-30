using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;
using System.Windows;

namespace BookingApp.Services
{
    public class ForumService
    {
        private readonly IForumRepository _forumRepo;
        private readonly IForumCommentRepository _commentRepo;
        private readonly IAccommodationRepository _accRepo;
        private readonly NotificationService _notificationService;

        public ForumService(
            IForumRepository forumRepo,
            IForumCommentRepository commentRepo,
            IAccommodationRepository accRepo,
            NotificationService notificationService)
        {
            _forumRepo = forumRepo;
            _commentRepo = commentRepo;
            _accRepo = accRepo;
            _notificationService = notificationService;
        }

        public IEnumerable<ForumDTO> SearchForums(string? country, string? city)
        {
            return _forumRepo.Search(country, city)
                .Select(MapForumToDto);
        }

        public IEnumerable<string> GetAllCountries()
        {
            return _forumRepo.GetAll()
                .Select(f => f.Country)
                .Distinct()
                .OrderBy(c => c);
        }

        public IEnumerable<string> GetCitiesByCountry(string country)
        {
            return _forumRepo.GetAll()
                .Where(f => f.Country.Equals(country, StringComparison.OrdinalIgnoreCase))
                .Select(f => f.City)
                .Distinct()
                .OrderBy(c => c);
        }

        public ForumDTO? OpenForumAndNotifyOwners(int forumId)
        {
            var forum = _forumRepo.GetById(forumId);
            if (forum == null)
            {
                MessageBox.Show("Forum not found.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }

            if (!forum.NotificationsSent)
            {
                NotifyOwnersForLocation(forum.LocationId,
                    $"A forum has been opened for {forum.City}. You can join the discussion.");
                forum.NotificationsSent = true;
                _forumRepo.Update(forum);
            }

            return MapForumToDto(forum);
        }
        public bool OwnerHasAccommodationAtLocation(int ownerId, int locationId)
        {
            return _accRepo.HasAccommodation(ownerId, locationId);
        }

        public (ForumDTO forum, List<ForumCommentDTO> comments) GetDetails(int forumId)
        {
            var f = _forumRepo.GetById(forumId);
            if (f == null)
            {
                MessageBox.Show("Forum not found.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return (new ForumDTO(), new List<ForumCommentDTO>());
            }

            var comments = _commentRepo.GetByForum(forumId)
                .OrderByDescending(c => c.CreatedAt)
                .Select(MapCommentToDto)
                .ToList();

            return (MapForumToDto(f), comments);
        }

        public ForumCommentDTO? AddComment(int forumId, int userId, string username, bool isOwner, bool hasVisitedLocation, string text)
        {
            var forum = _forumRepo.GetById(forumId);
            if (forum == null)
            {
                MessageBox.Show("Forum not found.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }

            if (isOwner)
            {
                if (!_accRepo.HasAccommodation(userId, forum.LocationId))
                {
                    MessageBox.Show("Owner does not have an accommodation at this location.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return null;
                }
            }

            var added = _commentRepo.Add(new ForumComment
            {
                ForumId = forumId,
                UserId = userId,
                Username = username,
                IsOwner = isOwner,
                HasVisitedLocation = hasVisitedLocation,
                Text = text,
                CreatedAt = DateTime.Now,
                ReportedBy = new HashSet<int>()
            });

            RecalculateVeryUseful(forumId);

            return MapCommentToDto(added);
        }

        public void ReportGuestComment(int reporterOwnerId, int forumId, int commentId)
        {
            var forum = _forumRepo.GetById(forumId);
            if (forum == null)
            {
                MessageBox.Show("Forum not found.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!_accRepo.HasAccommodation(reporterOwnerId, forum.LocationId))
            {
                MessageBox.Show("Owner cannot report at this location.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var comments = _commentRepo.GetByForum(forumId);
            var target = comments.FirstOrDefault(c => c.Id == commentId);
            if (target == null)
            {
                MessageBox.Show("Comment not found.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (target.IsOwner)
            {
                MessageBox.Show("Cannot report owner comments.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (target.HasVisitedLocation)
            {
                MessageBox.Show("Cannot report guest who has visited.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (target.ReportedBy.Contains(reporterOwnerId))
            {
                MessageBox.Show("You have already reported this comment.", "Info",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            target.ReportedBy.Add(reporterOwnerId);
            target.ReportsCount++;
        }

        private void RecalculateVeryUseful(int forumId)
        {
            var f = _forumRepo.GetById(forumId);
            if (f == null) return;

            var comments = _commentRepo.GetByForum(forumId);
            var owners = comments.Count(c => c.IsOwner);
            var guestsValid = comments.Count(c => !c.IsOwner && c.HasVisitedLocation);

            var flag = owners >= 10 && guestsValid >= 20;
            if (flag != f.IsVeryUseful)
            {
                f.IsVeryUseful = flag;
                _forumRepo.Update(f);
            }
        }

        private void NotifyOwnersForLocation(int locationId, string message)
        {
            var ownerIds = _accRepo.GetOwnerIdsByLocation(locationId).Distinct();
            foreach (var oid in ownerIds)
                _notificationService.AddForumNotification(oid, message);
        }

        private ForumDTO MapForumToDto(Forum f)
        {
            var comments = _commentRepo.GetByForum(f.Id);
            var owners = comments.Count(c => c.IsOwner);
            var guestsValid = comments.Count(c => !c.IsOwner && c.HasVisitedLocation);
            var guestsInvalid = comments.Count(c => !c.IsOwner && !c.HasVisitedLocation);

            return new ForumDTO
            {
                Id = f.Id,
                LocationId = f.LocationId,
                Country = f.Country,
                City = f.City,
                Title = f.Title,
                IsVeryUseful = owners >= 10 && guestsValid >= 20,
                OwnerCommentsCount = owners,
                ValidGuestCommentsCount = guestsValid,
                InvalidGuestCommentsCount = guestsInvalid
            };
        }


        private ForumCommentDTO MapCommentToDto(ForumComment c) => new ForumCommentDTO
        {
            Id = c.Id,
            ForumId = c.ForumId,
            Username = c.Username,
            IsOwner = c.IsOwner,
            HasVisitedLocation = c.HasVisitedLocation,
            Text = c.Text,
            ReportsCount = c.ReportsCount,
            CreatedAt = c.CreatedAt
        };
    }
}
