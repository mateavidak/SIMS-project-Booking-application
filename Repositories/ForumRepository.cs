using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BookingApp.Repositories
{
    public class ForumRepository : IForumRepository
    {
        private readonly string _filePath = "../../../Resources/Data/forums.csv";
        private readonly List<Forum> _forums;
        private int _nextId;

        public ForumRepository()
        {
            _forums = Load();
            _nextId = _forums.Any() ? _forums.Max(f => f.Id) + 1 : 1;
        }

        private List<Forum> Load()
        {
            if (!File.Exists(_filePath))
                return new List<Forum>();

            return File.ReadAllLines(_filePath)
                       .Where(line => !string.IsNullOrWhiteSpace(line))
                       .Select(Forum.FromCSV)
                       .ToList();
        }

        private void SaveAll()
        {
            File.WriteAllLines(_filePath, _forums.Select(f => f.ToCSV()));
        }

        public List<Forum> GetAll() => new List<Forum>(_forums);

        public Forum GetById(int id) => _forums.FirstOrDefault(f => f.Id == id);

        public void Save(Forum forum)
        {
            forum.Id = _nextId++;
            _forums.Add(forum);
            SaveAll();
        }

        public void Update(Forum forum)
        {
            var index = _forums.FindIndex(f => f.Id == forum.Id);
            if (index != -1)
            {
                _forums[index] = forum;
                SaveAll();
            }
        }
    }
}
