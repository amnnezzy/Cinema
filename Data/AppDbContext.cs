using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Sqlite;
using MovieApp.Models;

namespace MovieApp.Data 
{
    internal class AppDbContext : DbContext
    {
        private static readonly string dbPath = Path.Combine(AppContext.BaseDirectory, "movies.db");
        public DbSet<Movie> Movies => Set<Movie>();

        public AppDbContext() => Database.EnsureCreated();
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movie>(entity => { entity.ToTable("movies"); entity.HasKey(e => e.Id); });
        }
    }
}
