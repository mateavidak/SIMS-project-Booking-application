using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;

namespace BookingApp.Repositories
{
    public class ForumRepository : IForumRepository
    {
        public Forum Save(Forum forum)
        {
            forum.Id = MockupData.NextForumId++;
            MockupData.Forums.Add(forum);
            MockupData.Comments[forum.Id] = new List<ForumComment>();
            return forum;
        }

        public void Update(Forum forum)
        {
            var idx = MockupData.Forums.FindIndex(f => f.Id == forum.Id);
            if (idx >= 0) MockupData.Forums[idx] = forum;
        }

        public Forum? GetById(int id) =>
            MockupData.Forums.FirstOrDefault(f => f.Id == id);

        public IEnumerable<Forum> Search(string? country, string? city)
        {
            var q = MockupData.Forums.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(country))
                q = q.Where(f => f.Country.ToLower() == country.ToLower());
            if (!string.IsNullOrWhiteSpace(city))
                q = q.Where(f => f.City.ToLower() == city.ToLower());
            return q;
        }
        public IEnumerable<Forum> GetAll()
        {
            return MockupData.Forums;
        }
    }
}

