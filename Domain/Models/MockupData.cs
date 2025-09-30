using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;

namespace BookingApp.Repositories
{
    internal static class MockupData
    {
        public static List<Forum> Forums = new()
        {
            new Forum { Id = 1, LocationId = 2, Country = "Serbia", City = "Novi Sad", Title = "Novi Sad – advices and and experiences" },
            new Forum { Id = 2, LocationId = 3, Country = "Serbia", City = "Belgrade", Title = "Belgrade – accommodation recommendations" }
        };

        public static Dictionary<int, List<ForumComment>> Comments = new()
        {
            [1] = new List<ForumComment>
            {
                new ForumComment { Id=1, ForumId=1, UserId=2, Username="Ivona", IsOwner=false, HasVisitedLocation=true, Text="Beautiful city!", ReportsCount=0 },
                new ForumComment { Id=2, ForumId=1, UserId=1, Username="Jelena", IsOwner=true, Text="Very good location.", ReportsCount=0 },
                new ForumComment { Id=3, ForumId=1, UserId=5, Username="Milan", IsOwner=false, HasVisitedLocation=false, Text="I heard it’s not that nice.", ReportsCount=0 },
                new ForumComment { Id=4, ForumId=1, UserId=6, Username="Petra", IsOwner=false, HasVisitedLocation=true, Text="I had a great time visiting museums.", ReportsCount=0 },
                new ForumComment { Id=5, ForumId=1, UserId=7, Username="Marko", IsOwner=false, HasVisitedLocation=true, Text="I think the traffic is terrible.", ReportsCount=0 },
                new ForumComment { Id=6, ForumId=1, UserId=8, Username="Stefan", IsOwner=true, Text="Plenty of restaurants nearby our apartment.", ReportsCount=0 },
                new ForumComment { Id=7, ForumId=1, UserId=9, Username="Katarina", IsOwner=false, HasVisitedLocation=true, Text="The river promenade is amazing!", ReportsCount=0 },
                new ForumComment { Id=8, ForumId=1, UserId=10, Username="Nikola", IsOwner=false, HasVisitedLocation=true, Text="Never been there, but people say it’s beautfiul.", ReportsCount=0 },
                new ForumComment { Id=9, ForumId=1, UserId=11, Username="Sanja", IsOwner=true, Text="Apartments are fully booked in summer.", ReportsCount=0 },
                new ForumComment { Id=10, ForumId=1, UserId=12, Username="Milos", IsOwner=false, HasVisitedLocation=true, Text="Loved the nightlife, clubs were awesome!", ReportsCount=0 },
                new ForumComment { Id=11, ForumId=1, UserId=13, Username="Ivana", IsOwner=false, HasVisitedLocation=true, Text="Didn’t visit, but it looks boring.", ReportsCount=0 },
                new ForumComment { Id=12, ForumId=1, UserId=14, Username="Andrej", IsOwner=true, Text="Good location for families, very quiet area.", ReportsCount=0 },
                new ForumComment { Id=13, ForumId=1, UserId=15, Username="Mina", IsOwner=false, HasVisitedLocation=true, Text="The food is amazing, try local specialties.", ReportsCount=0 },
                new ForumComment { Id=14, ForumId=1, UserId=16, Username="Sara", IsOwner=false, HasVisitedLocation=false, Text="Never been there but it seems unsafe.", ReportsCount=0 },
                new ForumComment { Id=15, ForumId=1, UserId=17, Username="Uros", IsOwner=true, Text="Our accommodation is near the city center.", ReportsCount=0 },
                new ForumComment { Id=16, ForumId=1, UserId=18, Username="Tamara", IsOwner=false, HasVisitedLocation=true, Text="Really enjoyed the parks and green spaces.", ReportsCount=0 },
                new ForumComment { Id=17, ForumId=1, UserId=19, Username="Jovan", IsOwner=false, HasVisitedLocation=true, Text="From what I read online, it’s worth visiting.", ReportsCount=0 },
                new ForumComment { Id=18, ForumId=1, UserId=20, Username="Milica", IsOwner=true, Text="Best time to visit is spring.", ReportsCount=0 },
                new ForumComment { Id=19, ForumId=1, UserId=21, Username="Bojan", IsOwner=false, HasVisitedLocation=true, Text="Locals were very friendly, felt like home.", ReportsCount=0 },
                new ForumComment { Id=20, ForumId=1, UserId=22, Username="Teodora", IsOwner=false, HasVisitedLocation=true, Text="I think it’s too small for a vacation.", ReportsCount=0 },
                new ForumComment { Id=21, ForumId=1, UserId=23, Username="Aleksandar", IsOwner=true, Text="Plenty of cultural events all year long.", ReportsCount=0 },
                new ForumComment { Id=22, ForumId=1, UserId=24, Username="Jelena", IsOwner=false, HasVisitedLocation=true, Text="I would definitely go again, loved every part.", ReportsCount=0 },
                new ForumComment { Id=23, ForumId=1, UserId=25, Username="Vladimir", IsOwner=false, HasVisitedLocation=true, Text="Doesn’t look attractive in photos.", ReportsCount=0 },
                new ForumComment { Id=24, ForumId=1, UserId=26, Username="Radovan", IsOwner=true, Text="Great place for short stays.", ReportsCount=0 },
                new ForumComment { Id=25, ForumId=1, UserId=27, Username="Zorana", IsOwner=true, Text="Our guests often compliment the cleanliness.", ReportsCount=0 },
                new ForumComment { Id=26, ForumId=1, UserId=28, Username="Nenad", IsOwner=true, Text="Perfect for students and young travelers.", ReportsCount=0 },
                new ForumComment { Id=27, ForumId=1, UserId=29, Username="Dragana", IsOwner=true, Text="We have plenty of repeat visitors every year.", ReportsCount=0 },
                new ForumComment { Id=28, ForumId=1, UserId=30, Username="Lazar", IsOwner=false, HasVisitedLocation=true, Text="The old town is wonderful!", ReportsCount=0 },
                new ForumComment { Id=29, ForumId=1, UserId=31, Username="Jasmina", IsOwner=false, HasVisitedLocation=true, Text="Visited, it is very beautiful.", ReportsCount=0 },
                new ForumComment { Id=30, ForumId=1, UserId=32, Username="Milos", IsOwner=false, HasVisitedLocation=true, Text="I really enjoyed the local wine.", ReportsCount=0 },
                new ForumComment { Id=31, ForumId=1, UserId=33, Username="Danica", IsOwner=false, HasVisitedLocation=true, Text="Public transport was easy to use.", ReportsCount=0 },
                new ForumComment { Id=32, ForumId=1, UserId=34, Username="Stevan", IsOwner=false, HasVisitedLocation=true, Text="From what I have seen, beautiful city.", ReportsCount=0 },
                new ForumComment { Id=33, ForumId=1, UserId=35, Username="Kristina", IsOwner=false, HasVisitedLocation=true, Text="Loved the architecture!", ReportsCount=0 }

            },
            [2] = new List<ForumComment>
            {
                new ForumComment { Id=1, ForumId=1, UserId=2, Username="Zika", IsOwner=false, HasVisitedLocation=true, Text="Such a beautiful city!", ReportsCount=0 },
                new ForumComment { Id=2, ForumId=1, UserId=1, Username="Jelena", IsOwner=true, Text="Very good location.", ReportsCount=0 },
                new ForumComment { Id=3, ForumId=1, UserId=5, Username="Milan", IsOwner=false, HasVisitedLocation=false, Text="I heard it’s not that nice.", ReportsCount=0 },
                new ForumComment { Id=4, ForumId=1, UserId=6, Username="Petra", IsOwner=false, HasVisitedLocation=true, Text="I had a great time visiting museums.", ReportsCount=0 },
                new ForumComment { Id=5, ForumId=1, UserId=7, Username="Marko", IsOwner=false, HasVisitedLocation=true, Text="I think the traffic is terrible.", ReportsCount=0 }
            }
        };

        internal static int NextForumId = 3;
        internal static int NextCommentId = 4;
        internal static int NextNotificationId = 1;
    }
}

