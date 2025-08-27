using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using System.Collections.Generic;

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

    }
}

