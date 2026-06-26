using Microsoft.EntityFrameworkCore;
using MovieApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieApp.Data
{
    public class crudDB
    {
        private AppDbContext db = new AppDbContext();
        public List<Movie> GetAllMovies()
        {
            return db.Movies.ToList();
        }
        public void AddMovie(Movie movie)
        {
            db.Movies.Add(movie);
            db.SaveChanges();
        }

        public Movie GetMovieById(int id)
        {
            return db.Movies.Find(id);
        }

        public void UpdateMovie(Movie movie)
        {
            db.Movies.Update(movie);
            db.SaveChanges();
        }

        public void DeleteMovie(int id)
        {
            var movie = db.Movies.Find(id);
            if (movie != null)
            {
                db.Movies.Remove(movie);
                db.SaveChanges();
            }
        }

        public List<Movie> SearchMovies(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return GetAllMovies();
            return db.Movies.Where(m => m.Title.ToLower().Contains(searchText.ToLower()) || m.Director.ToLower().Contains(searchText.ToLower())).ToList();

        }

        public int GetMoviesCount()
        {
            return db.Movies.Count();
        }

        public double GetAverageRating()
        {
            var movies = db.Movies.Where(m => m.Rating.HasValue).ToList();
            if (!movies.Any()) return 0;
            return movies.Average(m => m.Rating.Value);
        }

        public string GetFavoriteGenre()
        {
            try
            {
                var movies = db.Movies.Where(m => !string.IsNullOrWhiteSpace(m.Genre)).ToList();
                var allGenres = movies.SelectMany(m => m.Genre.Split(',', StringSplitOptions.RemoveEmptyEntries)).Select(m => m.Trim().ToLower()).ToList();
                if (!allGenres.Any()) return "Нет данных";
                var favGenre = allGenres.GroupBy(g => g).OrderByDescending(g => g.Count()).First().Key;
                return favGenre;
            }
            catch (Exception ex)
            { 
                return $"Ошибка: {ex.Message}";
            }
        }

        public Dictionary<string, int> GetStatusStats()
        {
            var stats = new Dictionary<string, int>();
            stats["В планах"] = db.Movies.Count(m => m.Status == "В планах");
            stats["Смотрю"] = db.Movies.Count(m => m.Status == "Смотрю");
            stats["Посмотрел"] = db.Movies.Count(m => m.Status == "Посмотрел");
            return stats;
        }
    
    }
}
