using System.Collections.Generic;
using BookingApp.Domain.Models;

namespace BookingApp.Domain.IRepositories
{
    public interface IImageRepository
    {
        Image Add(string path);
        Image? GetById(int id);
        List<Image> GetByIds(IEnumerable<int> ids);
        Image Save(Image image);
        Image AddFromFile(int ownerId, string sourcePath);
        Image AddTouristImage(string sourcePath);
    }
}

