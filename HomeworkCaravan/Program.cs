using System;
using System.Collections.Generic;
using System.Text;

namespace HomeworkCaravan
{
    public class Program
    {
        static void Main(string[] args)
        {
            //Стъпка 1: Създаване на обекти от класа Caravan
            Caravan caravan1 = new Caravan(1, "Family", 2, 5, true);
            Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true);
            Console.WriteLine($"Caravan ID: {caravan1.Id}, Model: {caravan1.Model}, Min Guests: {caravan1.MinGuests}, Max Guests: {caravan1.MaxGuests}, Available: {caravan1.isAvailable}");
            Console.WriteLine($"Caravan ID: {caravan2.Id}, Model: {caravan2.Model}, Min Guests: {caravan2.MinGuests}, Max Guests: {caravan2.MaxGuests}, Available: {caravan2.isAvailable}");
        }
    }
}