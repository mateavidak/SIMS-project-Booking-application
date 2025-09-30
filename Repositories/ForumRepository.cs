using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
﻿using System;
using System.Text;
using System.Threading.Tasks;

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

        /*
        public Forum Save(Forum forum)
        {
            forum.Id = MockupData.NextForumId++;
            MockupData.Forums.Add(forum);
            MockupData.Comments[forum.Id] = new List<ForumComment>();
            return forum;
        }*/

        public void Update(Forum forum)
        {
            var index = _forums.FindIndex(f => f.Id == forum.Id);
            if (index != -1)
            {
                _forums[index] = forum;
                SaveAll();
            }

            //var idx = MockupData.Forums.FindIndex(f => f.Id == forum.Id);
            //if (idx >= 0) MockupData.Forums[idx] = forum;
        }

        /*public Forum? GetById(int id) =>
          MockupData.Forums.FirstOrDefault(f => f.Id == id);*/

        /*public IEnumerable<Forum> Search(string? country, string? city)
        {
            var q = MockupData.Forums.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(country))
                q = q.Where(f => f.Country.ToLower() == country.ToLower());
            if (!string.IsNullOrWhiteSpace(city))
                q = q.Where(f => f.City.ToLower() == city.ToLower());
            return q;
        }*/

        /*public IEnumerable<Forum> GetAll()
        {
            return MockupData.Forums;
        }*/
    }
}

        

       

