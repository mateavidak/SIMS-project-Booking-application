using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BookingApp.Services
{
    public class ForumService
    {
        private readonly IForumRepository _repository;
        private readonly ILocationRepository _locationRepository;
        private readonly IForumCommentRepository _commentRepository;
        private readonly IAccommodationReservationRepository _reservationRepository;
        private readonly IAccommodationRepository _accommodationRepository;
        private readonly NotificationService _notificationService;


        private const char CommentInnerSep = '|';
        private const char CommentListSep = ';';

        private static string EncodeComment(string author, string text)
              => $"{author}{CommentInnerSep}{text}";


        public ForumService(IForumRepository repository, ILocationRepository locationRepository, IForumCommentRepository commentRepository, IAccommodationReservationRepository reservationRepository, IAccommodationRepository accommodationRepository)
        {
            _repository = repository;
            _locationRepository = locationRepository;
            _commentRepository = commentRepository;
            _reservationRepository = reservationRepository;
            _accommodationRepository = accommodationRepository;
        }
        public ForumService(
            IForumRepository forumRepo,
            IForumCommentRepository commentRepo,
            IAccommodationRepository accRepo,
            NotificationService notificationService)
        {
            _repository = forumRepo;
            _commentRepository = commentRepo;
            _accommodationRepository = accRepo;
            _notificationService = notificationService;
        }

        private static ForumCommentDTO DecodeComment(string raw, string defaultAuthorIfMissing = "unknown")
        {
            var idx = raw.IndexOf(CommentInnerSep);
            if (idx < 0) return new ForumCommentDTO { Author = defaultAuthorIfMissing, Text = raw };
            return new ForumCommentDTO
            {
                Author = raw[..idx],
                Text = raw[(idx + 1)..]
            };
        }
        public List<ForumDTO> GetAll()
        {
            var forums = _repository.GetAll();

            return forums.Select(f =>
            {
                var location = _locationRepository.GetById(f.LocationId);
                var comments = _commentRepository.GetByForumId(f.Id);

                return new ForumDTO
                {
                    Id = f.Id,
                    Location = f.LocationId.ToString(),
                    LocationName = location != null ? location.ToString() : "Unknown",
                    FirstComment = comments.FirstOrDefault()?.Text ?? "",
                    Creator = f.Creator,
                    CommentsCount = comments.Count,
                    IsClosed = f.IsClosed,
                    IsVeryUseful = comments.Count(c => c.IsGuestVisited) >= 20
                           && comments.Count(c => c.IsOwnerOnLocation) >= 10
                };
            }).ToList();
        }



        public void Create(int locationId, string firstComment, string creator)
        {
            var location = _locationRepository.GetById(locationId);
            if (location == null)
                throw new Exception("Location not found");

            var forum = new Forum
            {
                LocationId = location.Id,
                Creator = creator,
                IsClosed = false
            };

            _repository.Save(forum);

            var comment = new ForumComment
            {
                ForumId = forum.Id,
                Author = creator,
                Text = firstComment,
                IsGuestVisited = false,
                IsOwnerOnLocation = false
            };

            _commentRepository.Save(comment);
        }


        public ForumDetailsDTO GetDetails(int forumId)
        {
            var forum = _repository.GetById(forumId);
            if (forum == null) return null;

            var location = _locationRepository.GetById(forum.LocationId);

            var comments = _commentRepository.GetByForumId(forumId)
                .Select(c => new ForumCommentDTO
                {
                    Author = c.Author,
                    Text = c.Text,
                    IsGuestVisited = c.IsGuestVisited,
                    IsOwnerOnLocation = c.IsOwnerOnLocation
                })
                .ToList();

            return new ForumDetailsDTO
            {
                Id = forum.Id,
                LocationName = location != null ? location.ToString() : "Unknown",
                Creator = forum.Creator,
                IsClosed = forum.IsClosed,
                Comments = comments
            };
        }

        public void AddComment(int forumId, string author, string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            var forum = _repository.GetById(forumId);
            if (forum == null) throw new Exception("Forum not found");
            if (forum.IsClosed) throw new Exception("Forum is closed");

            bool hasVisited = _reservationRepository.GetAll()
                .Any(r => r.Guest.Username == author
                       && r.Accommodation.Location.Id == forum.LocationId
                       && r.Status == ReservationStatus.Past);

            bool isOwnerOnLocation = _accommodationRepository.GetAll()
                .Any(a =>
                {
                    var userRepo = new UserRepository();
                    var owner = userRepo.GetById(a.OwnerId);
                    return owner != null
                           && owner.Username == author
                           && a.Location.Id == forum.LocationId;
                });



            var comment = new ForumComment
            {
                ForumId = forumId,
                Author = author,
                Text = text,
                IsGuestVisited = hasVisited,
                IsOwnerOnLocation = isOwnerOnLocation
            };

            _commentRepository.Save(comment);
        }


        public ForumDetailsDTO GetForumDetails(int forumId)
        {
            var forum = _repository.GetById(forumId);
            if (forum == null) return null;

            var comments = _commentRepository.GetByForumId(forumId)
                .Select(c => new ForumCommentDTO
                {
                    Author = c.Author,
                    Text = c.Text,
                    IsGuestVisited = c.IsGuestVisited,
                    IsOwnerOnLocation = c.IsOwnerOnLocation
                }).ToList();

            var location = _locationRepository.GetById(forum.LocationId);

            return new ForumDetailsDTO
            {
                Id = forum.Id,
                LocationName = location?.ToString() ?? "Unknown",
                Creator = forum.Creator,
                IsClosed = forum.IsClosed,
                Comments = comments,
                IsVeryUseful = comments.Count(c => c.IsGuestVisited) >= 20
                               && comments.Count(c => c.IsOwnerOnLocation) >= 10
            };
        }

        public void CloseForum(int forumId)
        {
            var forum = _repository.GetById(forumId);
            if (forum == null) return;

            forum.IsClosed = true;
            _repository.Update(forum);
        }

    }
}
/*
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
*/
