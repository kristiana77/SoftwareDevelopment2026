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




        }
    }
}