using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;

namespace BookingApp.Repositories
{
    public class ForumCommentRepository : IForumCommentRepository
    {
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

