// ComplexTourPartRepository.cs - FIXED
using BookingApp.Domain.Models;
using BookingApp.Serializer;
using BookingApp.Domain.IRepositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BookingApp.Repositories
{
    public class ComplexTourPartRepository : IComplexTourPartRepository
    {
        private const string FilePath = "../../../Resources/Data/complex_tour_parts.csv";
        private readonly Serializer<ComplexTourPart> _serializer;
        private List<ComplexTourPart> _parts;

        public ComplexTourPartRepository()
        {
            try
            {
                _serializer = new Serializer<ComplexTourPart>();
                _parts = _serializer.FromCSV(FilePath) ?? new List<ComplexTourPart>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing ComplexTourPartRepository: {ex.Message}");
                _parts = new List<ComplexTourPart>();
            }
        }

        public List<ComplexTourPart> GetAll()
        {
            return _serializer.FromCSV(FilePath) ?? new List<ComplexTourPart>();
        }

        public List<ComplexTourPart> GetByComplexRequest(int complexRequestId)
        {
            _parts = _serializer.FromCSV(FilePath) ?? new List<ComplexTourPart>();
            return _parts.Where(p => p.ComplexTourRequestId == complexRequestId).ToList();
        }

        public ComplexTourPart Add(ComplexTourPart part)
        {
            part.Id = NextId();
            _parts = _serializer.FromCSV(FilePath) ?? new List<ComplexTourPart>();
            _parts.Add(part);
            _serializer.ToCSV(FilePath, _parts);
            return part;
        }

        public ComplexTourPart Update(ComplexTourPart part)
        {
            _parts = _serializer.FromCSV(FilePath) ?? new List<ComplexTourPart>();
            ComplexTourPart? existingPart = _parts.Find(p => p.Id == part.Id);

            if (existingPart != null)
            {
                existingPart.Description = part.Description;
                existingPart.Location = part.Location;
                existingPart.StartDate = part.StartDate;
                existingPart.EndDate = part.EndDate;
                existingPart.Language = part.Language;
                existingPart.NumberOfPeople = part.NumberOfPeople;
                existingPart.Status = part.Status;
                existingPart.GuideId = part.GuideId;
                existingPart.AcceptedDate = part.AcceptedDate;
            }

            _serializer.ToCSV(FilePath, _parts);
            return part;
        }

        public void Delete(ComplexTourPart part)
        {
            _parts = _serializer.FromCSV(FilePath) ?? new List<ComplexTourPart>();
            _parts.RemoveAll(p => p.Id == part.Id);
            _serializer.ToCSV(FilePath, _parts);
        }

        public void SaveAll(List<ComplexTourPart> parts)
        {
            _serializer.ToCSV(FilePath, parts);
        }

        private int NextId()
        {
            _parts = _serializer.FromCSV(FilePath) ?? new List<ComplexTourPart>();
            if (_parts.Count == 0) return 1;
            return _parts.Max(p => p.Id) + 1;
        }
    }
}