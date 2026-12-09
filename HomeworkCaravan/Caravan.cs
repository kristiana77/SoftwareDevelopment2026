using System;
using System.Collections.Generic;
using System.Text;

namespace HomeworkCaravan
{
            
    public class Caravan
    {   
        //Стъпка 1: Създаване на клас Caravan и конструктор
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


        //Стъпка 2: Създаване на метод за показване на състоянието
        public void PrintInfo()
        {                
            string availability = isAvailable ? "свободна" : "резервирана";
            Console.WriteLine($"Caravan ID: {Id}, Model: {Model}, Min Guests: {MinGuests}, Max Guests: {MaxGuests}, Available: {availability}");
        }


        //Стъпка 3: Създаване на метод за проверка на броя гости
        public bool CanAccommodate(int guests)
        {
        return guests >= MinGuests && guests <= MaxGuests;
        }

        //Стъпка 4: Reserve and Release
        public bool Reserve()
        {
            if (isAvailable)
            {  
                return false;
            }
            isAvailable = false;
            return true;
        }

        public void Release()
        {
            isAvailable = true;
        }
    }
}
