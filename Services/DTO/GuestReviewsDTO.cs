using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services.DTO
{
    public class GuestReviewsDTO
    {
        public string OwnerUsername { get; set; }       
        public string AccommodationName { get; set; }  
        public int Cleanliness { get; set; }
        public int RuleCompliance { get; set; }
        public string Comment { get; set; }            
        public string CleanlinessStars => new string('★', Cleanliness) + new string('☆', 5 - Cleanliness);
        public string RuleComplianceStars => new string('★', RuleCompliance) + new string('☆', 5 - RuleCompliance);
    }
}

