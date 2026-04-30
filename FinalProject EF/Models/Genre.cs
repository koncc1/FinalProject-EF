namespace FinalProject_EF.Models
{
    internal class Genre
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Movie> Movies { get; set; } = new();

    }
}
