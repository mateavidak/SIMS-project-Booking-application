using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;

namespace BookingApp.Domain.IRepositories
{
    public interface IForumCommentRepository
    {
        List<ForumComment> GetByForumId(int forumId);
        void Save(ForumComment comment);
       // IEnumerable<ForumComment> GetByForum(int forumId);
       // ForumComment Add(ForumComment comment);
       // void IncrementReport(int commentId);
    }
}
