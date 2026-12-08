using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Text.Json;

namespace ExamProject
{
    internal class ClubService
    {
        private readonly ClubRepository clubRepository;
        private readonly ClubData clubData;
        public Club FindById(int id)
        {
            foreach (var club in clubData.Clubs)
            {
                if (club.Id == id)
                {
                    return club;
                }

            }

            return null;
        }

        public ClubService(ClubRepository clubRepository)
        {
            this.clubRepository = clubRepository;
            this.clubData = clubRepository.Load();
        }

        public void AddClub(string name, DateOnly date)
        {
            name = name.Trim();
            if(string.IsNullOrWhiteSpace(name)||name.Length<3)
            {
                throw new ArgumentException("Името на клуба трябва да е поне 3 символа.");
            }
            if (date < DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ArgumentException("Датата на клуба не може да е в миналото.");
            }
            var club = new Club(clubData.NextId, name, date);
        }

        public IReadOnlyList<Club> GetAllClubs()
        {
            return clubData.Clubs;
        }

        public void DeleteClub(int id)
        {
            Club todo = FindById(id);

            if (todo == null)
                throw new ArgumentException("Няма club с такова ID");

            clubRepository.Club.Remove(todo);
        }

        public IReadOnlyList<Club> GetClubsByDate(DateOnly date)
        {
            throw new NotImplementedException();
        }
    }

    internal class Club
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateOnly Date { get; set; }

        public Club() { }

        public Club(int id, string name, DateOnly date)
        {
            Id = id; Name = name; Date = date;
        }
    }
}
