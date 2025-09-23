using BookingApp.Services.DTO;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class ForumService
    {
        private readonly IForumRepository _repository;

        public ForumService(IForumRepository repository)
        {
            _repository = repository;
        }

        public List<ForumDTO> GetAll()
        {
            return _repository.GetAll()
                .Select(f => new ForumDTO
                {
                    Id = f.Id,
                    Location = f.Location,
                    FirstComment = f.FirstComment,
                    Creator = f.Creator,
                    CommentsCount = f.Comments.Count,
                    IsClosed = f.IsClosed
                })
                .ToList();
        }

        public void Create(string location, string firstComment, string creator)
        {
            var forum = new Forum
            {
                Location = location,
                FirstComment = firstComment,
                Creator = creator
            };
            forum.Comments.Add(firstComment);

            _repository.Save(forum);
        }
    }
}
