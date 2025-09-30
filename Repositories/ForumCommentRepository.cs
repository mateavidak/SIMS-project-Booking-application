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
            _comments.Add(comment);
            SaveAll();
        }
    }
}
/*
        public IEnumerable<ForumComment> GetByForum(int forumId) =>
            MockupData.Comments.TryGetValue(forumId, out var list) ? list : Enumerable.Empty<ForumComment>();

        public ForumComment Add(ForumComment comment)
        {
            comment.Id = MockupData.NextCommentId++;
            if (!MockupData.Comments.ContainsKey(comment.ForumId))
                MockupData.Comments[comment.ForumId] = new List<ForumComment>();
            MockupData.Comments[comment.ForumId].Add(comment);
            return comment;
        }

        public void IncrementReport(int commentId)
        {
            foreach (var kv in MockupData.Comments)
            {
                var c = kv.Value.FirstOrDefault(x => x.Id == commentId);
                if (c != null) { c.ReportsCount++; return; }
            }
        }
    }
}

*/
