using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp31
{
    public class Movie
    {
        public string Title;
        public int Duration;

        public Movie(string title, int duration)
        {
            Title = title;
            Duration = duration;
        }
    }

    public class Seat
    {
        public int Number;
        public bool IsOccupied;

        public Seat(int number)
        {
            Number = number;
            IsOccupied = false;
        }

        public void Reserve()
        {
            if (IsOccupied)
            {
                Console.WriteLine("Ошибка: Место уже занято!");
            }
            else
            {
                IsOccupied = true;
                Console.WriteLine("Успех: Место успешно забронировано.");
            }
        }
    }

    public class CinemaHall
    {
        public Seat[] Seats = new Seat[10];

        public CinemaHall()
        {
            for (int i = 0; i < 10; i++)
            {
                Seats[i] = new Seat(i + 1);
            }
        }

        public void ShowSeats()
        {
            for (int i = 0; i < 10; i++)
            {
                if (Seats[i].IsOccupied)
                {
                    Console.Write($"[{Seats[i].Number}:X] ");
                }
                else
                {
                    Console.Write($"[{Seats[i].Number}: ] ");
                }
            }
            Console.WriteLine();
        }
    }

    public class BookingService
    {
        public Movie SelectedMovie;
        public CinemaHall Hall;

        public BookingService(Movie movie, CinemaHall hall)
        {
            SelectedMovie = movie;
            Hall = hall;
        }

        public void BookSeat(int seatNumber)
        {
            if (seatNumber >= 1 && seatNumber <= 10)
            {
                Hall.Seats[seatNumber - 1].Reserve();
            }
            else
            {
                Console.WriteLine("Ошибка: Неверный номер места.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Movie m1 = new Movie("Интерстеллар", 169);
            Movie m2 = new Movie("Начало", 148);

            Console.WriteLine("Список фильмов:");
            Console.WriteLine($"1. {m1.Title} ({m1.Duration} мин.)");
            Console.WriteLine($"2. {m2.Title} ({m2.Duration} мин.)");

            CinemaHall hall = new CinemaHall();
            Console.Write("\nВыберите фильм (1 или 2): ");
            int movieChoice = int.Parse(Console.ReadLine());
            Movie selected = (movieChoice == 1) ? m1 : m2;

            Console.WriteLine($"\nВы выбрали: {selected.Title}");
            Console.WriteLine("Схема зала:");
            hall.ShowSeats();

            Console.Write("\nВыберите номер места (1-10): ");
            int seatNum = int.Parse(Console.ReadLine());
            BookingService service = new BookingService(selected, hall);
            service.BookSeat(seatNum);

            Console.WriteLine("\nИтоговая схема зала:");
            hall.ShowSeats();

            Console.ReadLine();
        }
    }
}