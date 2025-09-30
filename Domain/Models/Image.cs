using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.Xml.Linq;

namespace BookingApp.Domain.Models
{
    public class Image : ISerializable, INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Path { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string str)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(str));
            }
        }
        public Image(){}
        public Image(string path)
        {
            Path = path;
        }

        public BitmapImage Bitmap
        {
            get
            {
                if (string.IsNullOrEmpty(Path)) return null;

                try
                {
                    var fullPath = System.IO.Path.GetFullPath(Path);
                    return new BitmapImage(new Uri(fullPath, UriKind.Absolute));
                }
                catch
                {
                    return null;
                }
            }
        }

        public string[] ToCSV()
        {
            string[] csvValues = { 
                Id.ToString(), 
                Path.ToString() 
            };

            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Path = Convert.ToString(values[1]);
        }
    }
}