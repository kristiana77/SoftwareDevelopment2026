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
        }
    }
}