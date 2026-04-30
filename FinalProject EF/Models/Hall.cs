namespace FinalProject_EF.Models
{
    internal class Hall
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int SeatsCount { get; set; }

        public List<Session> Sessions { get; set; } = new();
    }
}
