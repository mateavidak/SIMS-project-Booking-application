using BookingApp.Domain.Models;
using System.Collections.Generic;

namespace BookingApp.Domain.IRepositories
{
    public interface IForumCommentRepository
    {
        List<ForumComment> GetByForumId(int forumId);
        void Save(ForumComment comment);
    }
}
