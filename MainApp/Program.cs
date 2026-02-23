
using Npgsql;
using Domain.Models;
using Infrastructure.Services;


var factory = new DbConnectionFactory();
var movieService = new MovieService(factory);
var screeningService = new ScreeningService(factory);
var ticketService = new TicketService(factory);

while (true)
{
    Console.WriteLine("\n1. Show Movies");
    Console.WriteLine("2. Add Movie");
    Console.WriteLine("3. Delete Movie");
    Console.WriteLine("4. Show Screenings");
    Console.WriteLine("5. Buy Ticket");
    Console.WriteLine("0. Exit");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            var movies = movieService.GetAll();
            foreach (var m in movies)
                Console.WriteLine($"{m.Id}. {m.Title} ({m.Year})");
            break;

        case "2":
            var movie = new Movie();
            Console.Write("Title: ");
            movie.Title = Console.ReadLine();
            Console.Write("Director: ");
            movie.Director = Console.ReadLine();
            Console.Write("Year: ");
            movie.Year = int.Parse(Console.ReadLine());
            Console.Write("Duration: ");
            movie.Duration = int.Parse(Console.ReadLine());
            Console.Write("Genre: ");
            movie.Genre = Console.ReadLine();
            Console.Write("Description: ");
            movie.Description = Console.ReadLine();

            movieService.Add(movie);
            break;

        case "3":
            Console.Write("Movie ID: ");
            movieService.Delete(int.Parse(Console.ReadLine()));
            break;

        case "4":
            screeningService.ShowAll();
            break;

        case "5":
            Console.Write("Screening ID: ");
            int sid = int.Parse(Console.ReadLine());
            Console.Write("Name: ");
            string name = Console.ReadLine();
            Console.Write("Seat: ");
            string seat = Console.ReadLine();

            ticketService.BuyTicket(sid, name, seat);
            Console.WriteLine("Ticket purchased!");
            break;

        case "0":
            return;
    }
}