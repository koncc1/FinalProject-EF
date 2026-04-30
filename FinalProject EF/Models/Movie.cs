namespace FinalProject_EF.Models
{
    internal class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public int DurationMinutes { get; set; }

        public int GenreId { get; set; }
        public Genre Genre { get; set; }

        public List<Session> Sessions { get; set; } = new();

    }
}
