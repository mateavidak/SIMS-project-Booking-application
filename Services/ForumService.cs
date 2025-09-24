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
            forum.Comments.Add(firstComment);

            _repository.Save(forum);
        }

    }
}
