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

            //Стъпка 6: Безопасно въвеждане
            Console.WriteLine("Безопасно въвеждане");
            Console.Write("Въведи Id на каравана: ");
            string? idInput = Console.ReadLine();

            if (!int.TryParse(idInput, out int caravanId))
            {
                Console.WriteLine("Невалиден формат");
            }
            else if (caravanId <= 0)
            {
                Console.WriteLine("Id трябва да е положително");
            }
            else
            {
                Caravan? caravan = FindById(caravans, caravanId);
                if (caravan == null)
                {
                    Console.WriteLine("Няма каравана с такова Id");
                }
                else
                {
                    Console.Write("Въведи брой гости: ");
                    string? guestsInput = Console.ReadLine();

                    if (!int.TryParse(guestsInput, out int guestsCount))
                    {
                        Console.WriteLine("Невалиден формат");
                    }
                    else if (guestsCount <= 0)
                    {
                        Console.WriteLine("Броят гости трябва да е положително число");
                    }
                    else
                    {
                        bool canAccommodate = caravan.CanAccommodate(guestsCount);
                        Console.WriteLine($"CanAccommodate({guestsCount}) -> {canAccommodate}");
                    }



                }

            }

            //Стъпка 7: Филтриране без пормяна на обектите

            Console.WriteLine("Свободни каравани:");
            List<Caravan> availableCaravans = GetAvailableCaravans(caravans);

            if (availableCaravans.Count == 0)
            {
                Console.WriteLine("Няма свободни каравани.");
            }
            else
            {
                foreach (Caravan caravan in availableCaravans)
                {
                    caravan.PrintInfo();
                }
            }

            //Стъпка 8: Финален сценарий
            // 1. Покажи всички каравани
            Console.WriteLine("1. Всички каравани:");
            foreach (Caravan caravan in caravans)
            {
                caravan.PrintInfo();
            }

            // 2. Въведи Id и намери конкретна каравана
            Console.Write("2. Въведи Id на каравана: ");
            string? searchIdInput = Console.ReadLine();

            if (!int.TryParse(searchIdInput, out int searchId))
            {
                Console.WriteLine("Невалиден формат");
            }
            else if (searchId <= 0)
            {
                Console.WriteLine("Id трябва да е положително");
            }
            else
            {
                Caravan? targetCaravan = FindById(caravans, searchId);
                if (targetCaravan == null)
                {
                    Console.WriteLine("Няма каравана с такова Id");
                }
                else
                {
                    Console.WriteLine("Намерена каравана:");
                    targetCaravan.PrintInfo();

                    // 3. Ако караваната е намерена, въведи брой гости и провери дали е подходяща
                    Console.Write("3. Въведи брой гости: ");
                    string? partySizeInput = Console.ReadLine();

                    if (!int.TryParse(partySizeInput, out int partySize))
                    {
                        Console.WriteLine("Невалиден формат");
                    }
                    else if (partySize <= 0)
                    {
                        Console.WriteLine("Броят гости трябва да е положително число");
                    }
                    else
                    {
                        bool isSuitable = targetCaravan.CanAccommodate(partySize);
                        Console.WriteLine(isSuitable
                            ? "Караваната е подходяща."
                            : "Караваната не е подходяща.");

                        // 4. Ако е подходяща, опитай да я резервираш и използвай върнатата стойност от Reserve()
                        if (isSuitable)
                        {
                            bool reserved = targetCaravan.Reserve();
                            Console.WriteLine($"Резултат от Reserve(): {reserved}");
                            targetCaravan.PrintInfo();
                        }
                    }
                }
            }

            // 5. Покажи списъка само със свободните каравани
            Console.WriteLine("5. Списък със свободните каравани:");
            List<Caravan> freeCaravans = GetAvailableCaravans(caravans);
            if (freeCaravans.Count == 0)
            {
                Console.WriteLine("Няма свободни каравани.");
            }
            else
            {
                foreach (Caravan caravan in freeCaravans)
                {
                    caravan.PrintInfo();
                }
            }




        }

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


        static List<Caravan> GetAvailableCaravans(List<Caravan> caravans)
        {
            List<Caravan> available = new List<Caravan>();

            foreach (Caravan caravan in caravans)
            {
                if (caravan.isAvailable == true)
                {
                    available.Add(caravan);
                }
            }

            return available;
        }
    }

}