using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace ExamProject
{
    internal class Program
    {   
        ClubRepository clubRepository = new ClubRepository("clubs.json");
        ClubService clubService = new ClubService(clubRepository);
        
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1. Добавяне на клуб");
                Console.WriteLine("2. Показване на всички клубове");
                Console.WriteLine("3. Изтриване на клуб по Id");
                Console.WriteLine("4. Филтриране по дата");
                Console.WriteLine("0. Изход");
                Console.Write("Избор: ");

                switch (Console.ReadLine())
                    {
                    case "1":
                        Add(clubService);
                        break;
                    case "2":
                        ShowAll(clubService);
                        break;
                    case "3":
                        Delete(clubService);
                        break;
                    case "4":
                        FilterByDate(clubService);
                        break;
                    case "0":
                    case null:
                        return;
                    }
            }
        

        
        }

        static void Add(ClubService clubService )
        {
            Console.Write("Въведи име: ");
            string name = Console.ReadLine();
            Console.Write("Въведи ден: ");
            DateOnly day;
            while (!DateOnly.TryParse(Console.ReadLine(), out day))
            {
                Console.Write("Невалиден формат. Опитай пак: ");
            }

            clubService.AddClub(name, day);
            Console.WriteLine("Клубът е добавен.");
        }

        static void ShowAll(ClubService clubService)
        {
            var clubs=clubService.GetAllClubs();
            if (clubs == null) Console.WriteLine("nqma klubove");
            foreach(var club in clubs)
            {
                Console.WriteLine($"Id: {club.Id}, Name: {club.Name}, Date: {club.Date}");
            }
            Console.WriteLine("Предстои реализиране на изтриването.");

        }

        static void Delete(ClubService clubService)
        {

            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("=====  Изтрий задача =======\n");
            clubService(clubRepository);

            Console.Write("Избери Id: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Невалидно id.");
                Console.Write("Избери Id: ");
            }

            clubService.DeleteClub(id);

            Console.WriteLine("Клубът е изтрит.");
        }

        static void FilterByDate(ClubService clubService)
        {
            DateOnly dateOnly = new DateOnly();
            Console.Write("Избеви ден:");
            while (!DateOnly.TryParse(Console.ReadLine(), out dateOnly))
            {
                Console.WriteLine("Невалиден ден. Опитай пак: ");
            }

            Console.WriteLine("Предстои реализиране на филтрирането.");
        }

    }
}
