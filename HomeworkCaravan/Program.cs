using System;
using System.Collections.Generic;
using System.Text;

namespace HomeworkCaravan
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            //Стъпка 1: Създаване на обекти от класа Caravan
            Caravan caravan1 = new Caravan(1, "Family", 2, 5, true);
            Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true);
            Caravan caravan3 = new Caravan(3, "Comfort", 2, 4, true);

            //Стъпка 2: Извикване на метода PrintInfo
            Console.WriteLine("Състояние на караваните:");
            caravan1.PrintInfo();
            caravan2.PrintInfo();

            //Стъпка 3: Проверка на броя гости
            Console.WriteLine("Проверка на броя гости:");
            bool c1g2 = caravan1.CanAccommodate(2);

            Console.WriteLine($"Каравана 1 може ли да приеме 2 гости? {c1g2}");
            bool c1g5 = caravan1.CanAccommodate(5);

            Console.WriteLine($"Каравана 1 може ли да приеме 5 гости? {c1g5}");
            bool c1g1 = caravan1.CanAccommodate(1);

            Console.WriteLine($"Каравана 1 може ли да приеме 1 гост? {c1g1}");
            bool c2g3 = caravan2.CanAccommodate(3);
            Console.WriteLine($"Каравана 2 може ли да приеме 3 гости? {c2g3}");

            //Стъпка 4: Reserve and Release
            Console.WriteLine("Тест на Reserve и Release");
            bool firstReserve = caravan1.Reserve();
            Console.WriteLine($"Първо caravan1.Reserve(): {firstReserve}");
            caravan1.PrintInfo();
            caravan2.PrintInfo();

            bool secondReserve = caravan1.Reserve();
            Console.WriteLine($"Второ caravan1.Reserve(): {secondReserve}");
            caravan1.PrintInfo();
            caravan2.PrintInfo();

            caravan1.Release();
            Console.WriteLine("След caravan1.Release():");
            caravan1.PrintInfo();
            caravan2.PrintInfo();

            //Стъпка 5: Създаване на списък и Id
            static Caravan? FindById(List<Caravan> caravans, int id)
            {
                foreach (Caravan caravan in caravans)
                {
                    if (caravan.Id == id)
                    {
                        return caravan;
                    }
                }
                return null;
            }

            List<Caravan> caravans = new List<Caravan> { caravan1, caravan2, caravan3 };

            Console.WriteLine("Търсене по Id = 1:");
            Caravan? foundExisting = FindById(caravans, 1);
            if (foundExisting == null)
            {
                Console.WriteLine("Няма каравана с такова Id");
            }
            else
            {
                foundExisting.PrintInfo();
                bool reservedFound = foundExisting.Reserve();
                Console.WriteLine($"Резултат от Reserve() върху намерената: {reservedFound}");
                foundExisting.PrintInfo();
                Console.WriteLine("Проверка на caravan1 след резервация чрез found:");
                caravan1.PrintInfo();
                caravan1.Release(); // връщаме я свободна за следващите тестове
            }

            Console.WriteLine("Търсене по Id = 99:");
            Caravan? foundMissing = FindById(caravans, 99);
            if (foundMissing == null)
            {
                Console.WriteLine("Няма каравана с такова Id");
            }
            else
            {
                foundMissing.PrintInfo();
            }






        }
    }
}