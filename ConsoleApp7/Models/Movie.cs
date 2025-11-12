using System;
using MovieCollectionApp.Interfaces;

namespace MovieCollectionApp.Models
{
    public class Movie : Media, IPlayable
    {
        public Genre Genre { get; set; }
        public bool Watched { get; set; }

        public void Play()
        {
            Console.WriteLine($"Playing {Title}...");
        }

        public void Stop()
        {
            Console.WriteLine($"{Title} stopped.");
        }

        public void MarkAsWatched()
        {
            Watched = true;
        }

        public void MarkAsUnwatched()
        {
            Watched = false;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}, Year: {Year}, Genre: {Genre}, Watched: {Watched}");
        }
    }
}
