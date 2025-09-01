using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Serializer;

namespace BookingApp.Services
{
    public class ImageService
    {
        private readonly IImageRepository _imageRepository;

        public ImageService(IImageRepository imageRepository)
        {
            _imageRepository = imageRepository;
        }

        public Image AddImageFromFile(int ownerId, string filePath)
        {
            return _imageRepository.AddFromFile(ownerId, filePath);
        }
        public IReadOnlyList<Image> SaveAll(IEnumerable<Image> images)
        {
            if (images == null) return Array.Empty<Image>();
            var saved = new List<Image>();
            foreach (var img in images)
                saved.Add(_imageRepository.Save(img));
            return saved;
        }

    }
}

