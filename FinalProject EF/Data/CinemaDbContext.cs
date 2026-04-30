using FinalProject_EF.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_EF.Data
{
    internal class CinemaDbContext : DbContext
    {

        public DbSet<Genre> Genres { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Hall> Halls { get; set; }
        public DbSet<Session> Sessions { get; set; }



        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=CinemaDB;Trusted_Connection=True;");
        }


    }
}
