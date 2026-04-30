using FinalProject_EF.Data;
using FinalProject_EF.Models;
using Microsoft.EntityFrameworkCore;

using CinemaDbContext db = new CinemaDbContext();

db.Database.EnsureDeleted();
db.Database.EnsureCreated();


Genre action = new Genre { Name = "Action" };
Genre comedy = new Genre { Name = "Comedy" };
Genre horror = new Genre { Name = "Horror" };

db.Genres.Add(action);
db.Genres.Add(comedy);
db.Genres.Add(horror);

Hall hall1 = new Hall { Name = "Hall 1", SeatsCount = 100 };
Hall hall2 = new Hall { Name = "Hall 2", SeatsCount = 80 };

db.Halls.Add(hall1);
db.Halls.Add(hall2);




Movie movie1 = new Movie
{
    Title = "John Wick",
    Year = 2014,
    DurationMinutes = 2323,
    Genre = action
};

Movie movie2 = new Movie
{
    Title = "Barbie",
    Year = 2222,
    DurationMinutes = 99,
    Genre = comedy
};

Movie movie3 = new Movie
{
    Title = "Free fire",
    Year = 2067,
    DurationMinutes = 77,
    Genre = horror
};

db.Movies.Add(movie1);
db.Movies.Add(movie2);
db.Movies.Add(movie3);




Session session1 = new Session
{
    Movie = movie1,
    Hall = hall1,
    StartTime = new DateTime(2026, 5, 1, 18, 0, 0),
    TicketPrice = 180
};

Session session2 = new Session
{
    Movie = movie2,
    Hall = hall2,
    StartTime = new DateTime(2026, 5, 1, 20, 0, 0),
    TicketPrice = 150
};

Session session3 = new Session
{
    Movie = movie3,
    Hall = hall1,
    StartTime = new DateTime(2026, 5, 2, 21, 30, 0),
    TicketPrice = 200
};


db.Sessions.Add(session1);
db.Sessions.Add(session2);
db.Sessions.Add(session3);

db.SaveChanges();











// TASK 333333333333333333333


void AddMovie(string title, int year, int durationMinutes, int genreId)
{
    using CinemaDbContext db = new CinemaDbContext();

    Movie м = new Movie
    {
        Title = title,
        Year = year,
        DurationMinutes = durationMinutes,
        GenreId = genreId
    };

    db.Movies.Add(м);
    db.SaveChanges();
}



//Edit
void EditPrice(int sessionId, decimal newPrice)
{
    using CinemaDbContext db = new CinemaDbContext();

    Session session = db.Sessions.FirstOrDefault(x => x.Id == sessionId);

    if (session == null)
    {
        Console.WriteLine("Secion dont found");
        return;
    }

    session.TicketPrice = newPrice;

    db.SaveChanges();

}



void DeleteSession(int id)
{
    using CinemaDbContext db = new CinemaDbContext();

    Session session = db.Sessions.FirstOrDefault(x => x.Id == id);

    if (session == null)
    {
        Console.WriteLine("dont found");
        return;
    }

    db.Sessions.Remove(session);
    db.SaveChanges();

}


void ShowMovies()
{
    using CinemaDbContext db = new CinemaDbContext();

    List<Movie> movies = db.Movies.ToList();

    foreach (Movie movie in movies)
    {
        Console.WriteLine($"{movie.Id}, {movie.Title}, {movie.Year}.");
    }
}







//TASL 4

void movieWithGenre()
{
    using CinemaDbContext db = new CinemaDbContext();

    List<Movie> movies = db.Movies
        .Include(x => x.Genre)
        .ToList();

    foreach (Movie movie in movies)
    {
        Console.WriteLine($"{movie.Id}, {movie.Title}, {movie.Year}, and grnre: {movie.Genre.Name}");
    }
}



void SessionWithHall()
{
    using CinemaDbContext db = new CinemaDbContext();

    List<Session> sessions = db.Sessions
        .Include(x => x.Movie)
        .Include(x => x.Hall)
        .ToList();

    foreach (Session session in sessions)
    {
        Console.WriteLine($"{session.Hall.Name}, {session.Movie.Title}, {session.StartTime}, {session.TicketPrice}");
    }
}



void WIthGenre()
{
    using CinemaDbContext db = new CinemaDbContext();

    List<Session> sessions = db.Sessions
        .Include(x => x.Movie)
        .ThenInclude(x => x.Genre)
        .ToList();

    foreach (Session session in sessions)
    {
        Console.WriteLine($"{session.Movie.Title}, {session.Movie.Genre.Name}, {session.StartTime}, {session.TicketPrice}");
    }
}



AddMovie("Avatar", 2009, 162, 1);
ShowMovies();



//TASKK 5

void TimeMovie()
{
    using CinemaDbContext db = new CinemaDbContext();

    var movies = db.Movies
        .Where(x => x.DurationMinutes > 120)
        .ToList();

    foreach (var m in movies)
    {
        Console.WriteLine($"{m.Title}, {m.DurationMinutes} min");
    }
}



void CheapestSession()
{
    using CinemaDbContext db = new CinemaDbContext();

    var session = db.Sessions
        .Include(x => x.Movie)
        .Include(x => x.Hall)
        .OrderBy(x => x.TicketPrice)
        .FirstOrDefault();

    if (session == null)
    {
        Console.WriteLine("No sessions");
        return;
    }

    Console.WriteLine($"{session.Movie.Title}, {session.Hall.Name}, {session.TicketPrice}");
}


void ShowTodaySessions()
{
    using CinemaDbContext db = new CinemaDbContext();

    DateTime today = DateTime.Today;

    var sessions = db.Sessions
        .Where(x => x.StartTime.Date == today)
        .ToList();

    foreach (var s in sessions)
    {
        Console.WriteLine($"{s.Id}. {s.StartTime}");
    }
}



void ShowSeatsByMovie(string movieTitle)
{
    using CinemaDbContext db = new CinemaDbContext();

    var totalSeats = db.Sessions
        .Include(x => x.Movie)
        .Include(x => x.Hall)
        .Where(x => x.Movie.Title == movieTitle)
        .Sum(x => x.Hall.SeatsCount);

    Console.WriteLine($"Seats in this film {movieTitle}: {totalSeats}");
}