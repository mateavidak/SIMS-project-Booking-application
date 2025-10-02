using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace BookingApp.Services
{
    public class ForumService
    {
        private readonly IForumRepository _forumRepo;
        private readonly IForumCommentRepository _commentRepo;
        private readonly IAccommodationRepository _accRepo;
        private readonly ILocationRepository _locationRepo;
        private readonly IAccommodationReservationRepository _reservationRepo;
        private readonly NotificationService _notificationService;

        public ForumService(
            IForumRepository forumRepo,
            IForumCommentRepository commentRepo,
            IAccommodationRepository accRepo,
            ILocationRepository locationRepo,
            IAccommodationReservationRepository reservationRepo,
            NotificationService notificationService = null)
        {
            _forumRepo = forumRepo;
            _commentRepo = commentRepo;
            _accRepo = accRepo;
            _locationRepo = locationRepo;
            _reservationRepo = reservationRepo;
            _notificationService = notificationService;
        }

        public List<ForumDTO> GetAll()
        {
            var forums = _forumRepo.GetAll();
            return forums.Select(MapForumToDto).ToList();
        }

        public IEnumerable<ForumDTO> SearchForums(string? country, string? city)
        {
            return _forumRepo.GetAll()
                .Where(f =>
                    (string.IsNullOrWhiteSpace(country) || f.Country.Equals(country, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrWhiteSpace(city) || f.City.Equals(city, StringComparison.OrdinalIgnoreCase))
                )
                .Select(MapForumToDto);
        }

        public ForumDetailsDTO GetForumDetails(int forumId, int currentOwnerId)
        {
            var forum = _forumRepo.GetById(forumId);
            if (forum == null) return null;

            var comments = _commentRepo.GetByForumId(forumId)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => MapCommentToDto(c, currentOwnerId))
                .ToList();

            var location = _locationRepo.GetById(forum.LocationId);

            return new ForumDetailsDTO
            {
                Id = forum.Id,
                LocationId = forum.LocationId,
                Title = forum.Title,
                Country = forum.Country,
                City = forum.City,
                LocationName = location != null ? $"{location.City}, {location.Country}"
                                                : $"{forum.City} ,  {forum.Country}",
                Creator = forum.Creator,
                IsClosed = forum.IsClosed,
                IsVeryUseful = forum.IsVeryUseful,
                Comments = comments
            };
        }

        public ForumDetailsDTO GetForumDetails(int forumId)
        {
            return GetForumDetails(forumId, -1);
        }

        public bool OwnerHasAccommodation(int ownerId, int locationId)
            => _accRepo.HasAccommodation(ownerId, locationId);

        public void Create(int locationId, string firstComment, string creator)
        {
            var location = _locationRepo.GetById(locationId);
            if (location == null)
                throw new Exception("Location not found");

            var forum = new Forum
            {
                LocationId = location.Id,
                Country = location.Country,
                City = location.City,
                Title = firstComment,
                Creator = creator,
                IsClosed = false,
                IsVeryUseful = false
            };

            _forumRepo.Save(forum);

            if (_notificationService != null)
            {
                var ownerIds = _accRepo.GetOwnerIdsByLocation(location.Id).Distinct();
                foreach (var oid in ownerIds)
                {
                    _notificationService.AddForumNotification(
                        oid,
                        $"A new forum \"{forum.Title}\" has been opened for {location.City}, {location.Country} by {creator}."
                    );
                }
            }
        }

        public ForumCommentDTO? AddComment(int forumId, int userId, string username, bool isOwner, bool hasVisitedLocation, string text)
        {
            var forum = _forumRepo.GetById(forumId);
            if (forum == null) return null;
            if (forum.IsClosed) return null;

            if (isOwner && !_accRepo.HasAccommodation(userId, forum.LocationId))
                return null;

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

            return MapCommentToDto(added, userId);
        }

        public void ReportGuestComment(int reporterOwnerId, int forumId, int commentId)
        {
            var forum = _forumRepo.GetById(forumId);
            if (forum == null) return;

            if (!_accRepo.HasAccommodation(reporterOwnerId, forum.LocationId))
            {
                MessageBox.Show("Owner cannot report at this location.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var comments = _commentRepo.GetByForumId(forumId);
            var target = comments.FirstOrDefault(c => c.Id == commentId);
            if (target == null) return;

            if (target.IsOwner || target.HasVisitedLocation) return;

            if (target.ReportedBy.Contains(reporterOwnerId)) return;

            target.ReportedBy.Add(reporterOwnerId);
            target.ReportsCount++;

            _commentRepo.Update(target);
        }

        public void CloseForum(int forumId)
        {
            var forum = _forumRepo.GetById(forumId);
            if (forum == null) return;

            forum.IsClosed = true;
            _forumRepo.Update(forum);
        }

        private void RecalculateVeryUseful(int forumId)
        {
            var f = _forumRepo.GetById(forumId);
            if (f == null) return;

            var comments = _commentRepo.GetByForumId(forumId);
            var owners = comments.Count(c => c.IsOwner);
            var guestsValid = comments.Count(c => !c.IsOwner && c.HasVisitedLocation);

            var flag = owners >= 10 && guestsValid >= 20;
            if (flag != f.IsVeryUseful)
            {
                f.IsVeryUseful = flag;
                _forumRepo.Update(f);
            }
        }

        private ForumDTO MapForumToDto(Forum f)
        {
            var comments = _commentRepo.GetByForumId(f.Id);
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
                Creator = f.Creator,

                CommentsCount = comments.Count + 1,

                IsClosed = f.IsClosed,
                IsVeryUseful = owners >= 10 && guestsValid >= 20,
                OwnerCommentsCount = owners,
                ValidGuestCommentsCount = guestsValid,
                InvalidGuestCommentsCount = guestsInvalid,

                LocationName = $"{f.City}, {f.Country}",
                FirstComment = f.Title
            };
        }


        private ForumCommentDTO MapCommentToDto(ForumComment c, int currentOwnerId)
        {
            var forum = _forumRepo.GetById(c.ForumId);
            bool ownerHasAccommodation = currentOwnerId > 0 && forum != null &&
                                         _accRepo.HasAccommodation(currentOwnerId, forum.LocationId);

            bool alreadyReported = currentOwnerId > 0 && c.ReportedBy.Contains(currentOwnerId);

            bool isInvalidGuestComment = !c.IsOwner && !c.HasVisitedLocation;

            return new ForumCommentDTO
            {
                Id = c.Id,
                ForumId = c.ForumId,
                Username = c.Username,
                IsOwner = c.IsOwner,
                HasVisitedLocation = c.HasVisitedLocation,
                Text = c.Text,
                ReportsCount = c.ReportsCount,
                CreatedAt = c.CreatedAt,

                IsReportVisible = isInvalidGuestComment,

                CanShowReportButton = isInvalidGuestComment,

                CanReportEnabled = isInvalidGuestComment && ownerHasAccommodation && !alreadyReported
            };
        }

        public IEnumerable<string> GetAllCountries()
        {
            return _forumRepo.GetAll()
                .Select(f => f.Country)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct()
                .OrderBy(c => c);
        }

        public IEnumerable<string> GetCitiesByCountry(string country)
        {
            if (string.IsNullOrWhiteSpace(country)) return Enumerable.Empty<string>();

            return _forumRepo.GetAll()
                .Where(f => f.Country.Equals(country, StringComparison.OrdinalIgnoreCase))
                .Select(f => f.City)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct()
                .OrderBy(c => c);
        }

    }
}
