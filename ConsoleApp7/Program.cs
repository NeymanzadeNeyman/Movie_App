using System;
using MovieCollectionApp.Models;
using MovieCollectionApp.Services;

namespace MovieCollectionApp
{
    class Program
    {
        static void Main(string[] args)
        {
            MovieManager manager = new MovieManager();

            while (true)
            {
                Console.WriteLine("\n=== Film Kolleksiya Menyusu ===");
                Console.WriteLine("1. Film əlavə et");
                Console.WriteLine("2. Bütün filmləri göstər");
                Console.WriteLine("3. Film sil");
                Console.WriteLine("4. Filmi izlənilib işarələ");
                Console.WriteLine("5. Filmi izlənilməyib işarələ");
                Console.WriteLine("0. Çıxış");

                Console.Write("Seçim edin: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddMovie(manager);
                        break;
                    case "2":
                        manager.Show();
                        break;
                    case "3":
                        Console.Write("Silinəcək filmin adını daxil edin: ");
                        string delTitle = Console.ReadLine();
                        manager.Remove(delTitle);
                        break;
                    case "4":
                        Console.Write("İzlənilib işarələnəcək filmin adını daxil edin: ");
                        string watchedTitle = Console.ReadLine();
                        manager.ToggleWatchedStatus(watchedTitle, true);
                        break;
                    case "5":
                        Console.Write("İzlənilməyib işarələnəcək filmin adını daxil edin: ");
                        string unwatchedTitle = Console.ReadLine();
                        manager.ToggleWatchedStatus(unwatchedTitle, false);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Yanlış seçim!");
                        break;
                }
            }
        }

        static void AddMovie(MovieManager manager)
        {
            Console.Write("Filmin adı: ");
            string title = Console.ReadLine();

            Console.Write("Filmin ili: ");
            int year = int.Parse(Console.ReadLine());

            Console.WriteLine("Janr seçin: Action, Comedy, Drama, Horror, SciFi, Romance, Documentary");
            string genreInput = Console.ReadLine();
            Genre genre = (Genre)Enum.Parse(typeof(Genre), genreInput, true);

            Movie movie = new Movie
            {
                Title = title,
                Year = year,
                Genre = genre,
                Watched = false
            };

            manager.Add(movie);
        }
    }
}
