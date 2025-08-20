using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;

namespace BookingApp.Domain.Models
{
     public class Owner : ISerializable
     {
            public int Id { get; set; }

            public Owner() { }
            public Owner(int id) => Id = id;

            public string[] ToCSV() 
            {
                string[] csvValues = { Id.ToString() };
                return csvValues;
            }
            public void FromCSV(string[] values) 
            {
                Id = int.Parse(values[0]);
            }
     }
 }

