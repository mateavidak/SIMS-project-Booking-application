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
    public class ForumCommentRepository : IForumCommentRepository
    {
        private readonly string _filePath = "../../../Resources/Data/forumComments.csv";
        private readonly List<ForumComment> _comments;

        public ForumCommentRepository()
        {
            _comments = Load();
        }

        private List<ForumComment> Load()
        {
            if (!File.Exists(_filePath)) return new List<ForumComment>();

            return File.ReadAllLines(_filePath)
                       .Where(l => !string.IsNullOrWhiteSpace(l))
                       .Select(ForumComment.FromCSV)
                       .ToList();
        }

        private void SaveAll()
        {
            File.WriteAllLines(_filePath, _comments.Select(c => c.ToCSV()));
        }

        public List<ForumComment> GetByForumId(int forumId)
        {
            return _comments.Where(c => c.ForumId == forumId).ToList();
        }

        public void Save(ForumComment comment)
        {
            if (comment.Id == 0)
            {
                int nextId = _comments.Any() ? _comments.Max(c => c.Id) + 1 : 1;
                comment.Id = nextId;
            }

            _comments.Add(comment);
            SaveAll();
        }

        public void Update(ForumComment comment)
        {
            var idx = _comments.FindIndex(c => c.Id == comment.Id);
            if (idx != -1)
            {
                _comments[idx] = comment;
                SaveAll();
            }
        }
        public ForumComment Add(ForumComment comment)
        {
            if (comment.Id == 0)
            {
                int nextId = _comments.Any() ? _comments.Max(c => c.Id) + 1 : 1;
                comment.Id = nextId;
            }

            _comments.Add(comment);
            SaveAll();
            return comment;
        }
    }
}