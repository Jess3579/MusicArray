using System;

namespace MusicArray
{
    class Program
    {
        // Enum above Main
        enum MusicGenre
        {
            Pop,
            Rock,
            HipHop,
            Country,
            RnB,
            Electronic
        }

        // Structure above Main
        struct Music
        {
            public string Title;
            public string Artist;
            public string Album;
            public double Length;
            public MusicGenre Genre;

            // Display method
            public string Display()
            {
                return "Title: " + Title
                    + "\nArtist: " + Artist
                    + "\nAlbum: " + Album
                    + "\nLength: " + Length + " minutes"
                    + "\nGenre: " + Genre;
            }

            // Set methods
            public void setTitle(string title)
            {
                Title = title;
            }

            public void setArtist(string artist)
            {
                Artist = artist;
            }

            public void setAlbum(string album)
            {
                Album = album;
            }

            public void setLength(double length)
            {
                Length = length;
            }

            public void setGenre(MusicGenre genre)
            {
                Genre = genre;
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("How many songs would you like to enter?");
            int size = int.Parse(Console.ReadLine());

            Music[] collection = new Music[size];

            try
            {
                for (int i = 0; i < size; i++)
                {
                    Console.WriteLine($"\nSong #{i + 1}");

                    Console.WriteLine("Enter song title:");
                    collection[i].setTitle(Console.ReadLine());

                    Console.WriteLine("Enter artist:");
                    collection[i].setArtist(Console.ReadLine());

                    Console.WriteLine("Enter album:");
                    collection[i].setAlbum(Console.ReadLine());

                    Console.WriteLine("Enter song length (minutes):");
                    collection[i].setLength(double.Parse(Console.ReadLine()));

                    Console.WriteLine("Pick a genre:");
                    Console.WriteLine("P - Pop\nR - Rock\nH - HipHop\nC - Country\nB - RnB\nE - Electronic");

                    char g = char.Parse(Console.ReadLine());
                    g = Char.ToUpper(g);

                    switch (g)
                    {
                        case 'P':
                            collection[i].setGenre(MusicGenre.Pop);
                            break;
                        case 'R':
                            collection[i].setGenre(MusicGenre.Rock);
                            break;
                        case 'H':
                            collection[i].setGenre(MusicGenre.HipHop);
                            break;
                        case 'C':
                            collection[i].setGenre(MusicGenre.Country);
                            break;
                        case 'B':
                            collection[i].setGenre(MusicGenre.RnB);
                            break;
                        case 'E':
                            collection[i].setGenre(MusicGenre.Electronic);
                            break;
                        default:
                            collection[i].setGenre(MusicGenre.Pop);
                            break;
                    }
                }
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }
            catch (FormatException e)
            {
                Console.WriteLine(e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                Console.WriteLine("\n--- Song Collection ---");
                for (int i = 0; i < size; i++)
                {
                    Console.WriteLine(collection[i].Display());
                    Console.WriteLine();
                }
            }
        }
    }
}