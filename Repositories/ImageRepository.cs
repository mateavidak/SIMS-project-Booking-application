using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BookingApp.Repositories
{
    public class ImageRepository: IImageRepository
    {
        private const string FilePath = "../../../Resources/Data/images.csv";
        private readonly Serializer<Image> _serializer = new();
        private List<Image> _images;

        public ImageRepository() => _images = _serializer.FromCSV(FilePath);

        private int NextId() => _images.Count == 0 ? 1 : _images.Max(i => i.Id) + 1;

        public Image Add(string path)
        {
            var img = new Image(path) { Id = NextId() };
            _images.Add(img);
            _serializer.ToCSV(FilePath, _images);
            return img;
        }

        public Image? GetById(int id)
        {
            _images = _serializer.FromCSV(FilePath);
            return _images.Find(i => i.Id == id);
        }

        public List<Image> GetByIds(IEnumerable<int> ids)
        {
            _images = _serializer.FromCSV(FilePath);
            return _images.Where(i => ids.Contains(i.Id)).ToList();
        }

        public Image Save(Image image)
        {
            image.Id = NextId();
            _images = _serializer.FromCSV(FilePath);
            _images.Add(image);
            _serializer.ToCSV(FilePath, _images);
            return image;
        }

        public Image AddFromFile(int ownerId, string sourcePath)
        {
            _images = _serializer.FromCSV(FilePath);

            string fileName = Path.GetFileName(sourcePath);
            string relative = Path.Combine("Resources", "Images", "Owner", fileName)
                              .Replace('\\', '/');

            var existing = _images.FirstOrDefault(i =>
                i.Path.Equals(relative, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
                return existing;

            int id = _images.Count == 0 ? 1 : _images.Max(i => i.Id) + 1;

            var img = new Image(relative) { Id = id };
            _images.Add(img);
            _serializer.ToCSV(FilePath, _images);

            return img;
        }

        public Image AddTouristImage(string sourcePath)
        {
            _images = _serializer.FromCSV(FilePath);

            string fileName = Path.GetFileName(sourcePath);
            string relativePath = Path.Combine("Resources", "Images", "Tourist", fileName).Replace('\\', '/');

            string absoluteFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "Tourist");
            Directory.CreateDirectory(absoluteFolder); // osiguraj da folder postoji

            string absolutePath = Path.Combine(absoluteFolder, fileName);
            if (!File.Exists(absolutePath))
            {
                File.Copy(sourcePath, absolutePath, true); // fizičko kopiranje
            }

            var existing = _images.FirstOrDefault(i => i.Path.Equals(relativePath, StringComparison.OrdinalIgnoreCase));
            if (existing != null) return existing;

            int id = NextId();
            var img = new Image(relativePath) { Id = id };
            _images.Add(img);
            _serializer.ToCSV(FilePath, _images);

            return img;
        }


    }
}

