using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class ForumService
    {
        private readonly IForumRepository _forumRepo;
        private readonly IAccommodationRepository _accRepo;
        private readonly ILocationRepository _locationRepo;
        private readonly IAccommodationReservationRepository _reservationRepo;
        private readonly NotificationService _notificationService;
        private readonly ForumCommentService _commentService;
        public ForumService(
            IForumRepository forumRepo,
            IForumCommentRepository commentRepo,
            IAccommodationRepository accRepo,
            ILocationRepository locationRepo,
            IAccommodationReservationRepository reservationRepo,
            NotificationService notificationService = null)
        {
            _forumRepo = forumRepo;
            _accRepo = accRepo;
            _locationRepo = locationRepo;
            _reservationRepo = reservationRepo;
            _notificationService = notificationService;
            _commentService = new ForumCommentService(commentRepo, forumRepo, accRepo);
        }
        public List<ForumDTO> GetAll()
        {
            var forums = _forumRepo.GetAll();
            return forums.Select(f =>
            {
                var comments = _commentService.GetByForum(f.Id);
                return ForumMapperService.MapForumToDto(f, comments);
            }).ToList();
        }
        public IEnumerable<ForumDTO> SearchForums(string? country, string? city)
        {
            return _forumRepo.GetAll()
                .Where(f =>
                    (string.IsNullOrWhiteSpace(country) || f.Country.Equals(country, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrWhiteSpace(city) || f.City.Equals(city, StringComparison.OrdinalIgnoreCase))
                )
                .Select(f =>
                {
                    var comments = _commentService.GetByForum(f.Id);
                    return ForumMapperService.MapForumToDto(f, comments);
                });
        }
        public ForumDetailsDTO GetForumDetails(int forumId, int currentOwnerId)
        {
            var forum = _forumRepo.GetById(forumId);
            if (forum == null) return null;

            var comments = _commentService.GetByForum(forumId)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => ForumMapperService.MapCommentToDto(c, currentOwnerId, forum, _accRepo))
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
        }
        public ForumCommentDTO? AddComment(int forumId, int userId, string username, bool isOwner, bool hasVisitedLocation, string text)
        {
            return _commentService.AddComment(forumId, userId, username, isOwner, hasVisitedLocation, text);
        }
        public void ReportGuestComment(int reporterOwnerId, int forumId, int commentId)
        {
            _commentService.ReportGuestComment(reporterOwnerId, forumId, commentId);
        }
        public void CloseForum(int forumId)
        {
            var forum = _forumRepo.GetById(forumId);
            if (forum == null) return;

            forum.IsClosed = true;
            _forumRepo.Update(forum);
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
        public bool UserHasVisitedLocation(int userId, int forumId)
        {
            var forum = _forumRepo.GetById(forumId);
            if (forum == null) return false;

            return _reservationRepo.GetAll()
                .Any(r => r.Guest != null &&
                          r.Guest.Id == userId &&
                          r.Accommodation.LocationId == forum.LocationId &&
                          r.EndDate < DateTime.Now);
        } 
    }
}