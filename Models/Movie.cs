using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieApp.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = "";
        public int? Year { get; set; }
        public string Director { get; set; } = "";
        public string Genre { get; set; } = "";
        [Range(1,1000)]
        public int? Duration { get; set; }
        [Range(1,10)]
        public int? Rating { get; set; }
        public string Status { get; set; } = "Планирую";
        public string Review { get; set; } = ""; // отзыв
        public string PosterPath { get; set; } = "";
        public DateTime DateAdded { get; set; } = DateTime.Now;

    }
}
