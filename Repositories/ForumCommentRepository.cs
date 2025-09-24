using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;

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
