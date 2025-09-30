using System.Collections.Generic;
using BookingApp.Serializer;

namespace BookingApp.Domain.Models
{
    public class ComplexTourRequest : ISerializable
    {
        public int Id { get; set; }
        public List<TourRequest> TourRequests { get; set; } = new();

        public ComplexTourRequest() { }

        public ComplexTourRequest(int id, List<TourRequest> tourRequests)
        {
            Id = id;
            TourRequests = tourRequests ?? new List<TourRequest>();
        }

        public string[] ToCSV()
        {
            string ids = string.Join(",", TourRequests?.ConvertAll(tr => tr.Id.ToString()) ?? new List<string>());
            return new[]
            {
                Id.ToString(),
                ids
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            TourRequests = new List<TourRequest>();

            if (values.Length > 1 && !string.IsNullOrWhiteSpace(values[1]))
            {
                var ids = values[1].Split(',');
                var repo = new Repositories.TourRequestRepository();
                foreach (var idStr in ids)
                {
                    if (int.TryParse(idStr, out int tid))
                    {
                        var req = repo.GetById(tid);
                        if (req != null) TourRequests.Add(req);
                    }
                }
            }
        }
    }
}
