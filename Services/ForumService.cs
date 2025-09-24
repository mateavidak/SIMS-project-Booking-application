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
        private readonly IForumRepository _repository;
        private readonly ILocationRepository _locationRepository;
        private const char CommentInnerSep = '|';   
        private const char CommentListSep = ';';

        private static string EncodeComment(string author, string text)
              => $"{author}{CommentInnerSep}{text}";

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
        public ForumService(IForumRepository repository, ILocationRepository locationRepository)
        {
            _repository = repository;
            _locationRepository = locationRepository;
        }

        public List<ForumDTO> GetAll()
        {
            return _repository.GetAll()
              .Select(f =>
              {
                  var location = _locationRepository.GetById(f.LocationId);
                  return new ForumDTO
                  {
                      Id = f.Id,
                      Location = location != null ? location.ToString() : "Unknown", 
                      LocationName = location != null ? location.ToString() : "Unknown", 
                      FirstComment = f.FirstComment,
                      Creator = f.Creator,
                      CommentsCount = f.Comments.Count,
                      IsClosed = f.IsClosed
                  };
              })
              .ToList();

        }


        public void Create(int locationId, string firstComment, string creator)
        {
            var location = _locationRepository.GetById(locationId);
            if (location == null)
                throw new Exception("Location not found");

            var forum = new Forum
            {
                LocationId = location.Id,
                FirstComment = firstComment,
                Creator = creator
            };
            forum.Comments.Add(EncodeComment(creator, firstComment));

            _repository.Save(forum);
        }

        public ForumDetailsDTO GetDetails(int id)
        {
            var f = _repository.GetById(id);
            if (f == null) return null;

            var loc = _locationRepository.GetById(f.LocationId);
            var comments = f.Comments.Select((c, i) =>
                DecodeComment(c, i == 0 ? f.Creator : "unknown")).ToList();

            return new ForumDetailsDTO
            {
                Id = f.Id,
                LocationName = loc != null ? loc.ToString() : "Unknown",
                Creator = f.Creator,
                IsClosed = f.IsClosed,
                Comments = comments
            };
        }

        public void AddComment(int forumId, string author, string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            var forum = _repository.GetById(forumId);
            if (forum == null) throw new Exception("Forum not found");
            if (forum.IsClosed) throw new Exception("Forum is closed");

            forum.Comments.Add(EncodeComment(author, text));
            _repository.Update(forum);
        }

    }
}
