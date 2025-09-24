using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services.DTO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class ForumService
    {
        private readonly IForumRepository _repository;
        private readonly ILocationRepository _locationRepository;
        private readonly IForumCommentRepository _commentRepository;
        private readonly IAccommodationReservationRepository _reservationRepository;
        private readonly IAccommodationRepository _accommodationRepository;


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
