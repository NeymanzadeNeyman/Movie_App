using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using MovieCollectionApp.Models;

namespace MovieCollectionApp.Services
{
    public class MovieManager
    {
        private readonly string _filePath = "Data/movies.json";

        public MovieManager()
        {
            if (!Directory.Exists("Data"))
                Directory.CreateDirectory("Data");

            if (!File.Exists(_filePath))
                File.WriteAllText(_filePath, "[]");
        }

        private List<Movie> ReadMovies()
        {
            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Movie>>(json) ?? new List<Movie>();
        }

        private void WriteMovies(List<Movie> movies)
        {
            string json = JsonSerializer.Serialize(movies, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        public void Add(Movie movie)
        {
            var movies = ReadMovies();
            movies.Add(movie);
            WriteMovies(movies);
            Console.WriteLine("Film uğurla əlavə olundu!");
        }

        public void Show()
        {
            var movies = ReadMovies();
            if (movies.Count == 0)
            {
                Console.WriteLine("Kolleksiyada film yoxdur.");
                return;
            }

            foreach (var movie in movies)
            {
                movie.DisplayInfo();
            }
        }

        public void Remove(string title)
        {
            var movies = ReadMovies();
            var movie = movies.FirstOrDefault(m => m.Title.Equals(title, StringComparison.OrdinalIgnoreCase));

            if (movie == null)
            {
                Console.WriteLine("Film tapılmadı!");
                return;
            }

            movies.Remove(movie);
            WriteMovies(movies);
            Console.WriteLine($"'{title}' silindi.");
        }

        public void ToggleWatchedStatus(string title, bool watched)
        {
            var movies = ReadMovies();
            var movie = movies.FirstOrDefault(m => m.Title.Equals(title, StringComparison.OrdinalIgnoreCase));

            if (movie == null)
            {
                Console.WriteLine("Film tapılmadı!");
                return;
            }

            movie.Watched = watched;
            WriteMovies(movies);
            Console.WriteLine($"'{movie.Title}' üçün izlənmə statusu yeniləndi: {watched}");
        }
    }
}
