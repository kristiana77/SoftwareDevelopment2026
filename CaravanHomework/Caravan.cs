using System;
using System.Collections.Generic;
using System.Text;

namespace CaravanHomework
{
    public class Caravan
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public int MinGuests { get; set; }
        public int MaxGuests { get; set; }
        public bool isAvailable { get; set; }


        public Caravan(int id, string model, int minGuests, int maxGuests, bool isAvailable)
        {
            Id = id;
            Model = model;
            MinGuests = minGuests;
            MaxGuests = maxGuests;
            this.isAvailable = isAvailable;
        }
    }

 
}
