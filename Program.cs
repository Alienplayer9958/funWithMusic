using System;

namespace funWithMusic
{
    class Program
    {
        enum Genre
        {
            Rock,
            RnB,
            Pop,
            Punk,
            Other
        }
        struct Music
        {
            public string Title;
            public string Artist;
            public string Album;
            public double Length; 
            public Genre Genre;

            public Music(string title, string artist, string album, double length, Genre genre)
            {
                Title = title;
                Artist = artist;
                Album = album;
                Length = length;
                Genre = genre;
            }

            public void Display()
            {
                Console.WriteLine($"Title: {Title}, Artist: {Artist}, Album: {Album}, Length: {Length}, Genre: {Genre}");
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter a song title:");
            string title = Console.ReadLine();

            Console.WriteLine("Enter the artist:");
            string artist = Console.ReadLine();

            Console.WriteLine("Enter the album:");
            string album = Console.ReadLine();

            Console.WriteLine("Enter the song length in minutes:");
            double length = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter genre: (0 = Rock, 1 = RnB, 2 = Pop, 3 = Punk, 4 = Other)");
            Genre genre = (Genre)int.Parse(Console.ReadLine());

            Music song = new Music(title, artist, album, length, genre);
            song.Display();
        }
    }
}