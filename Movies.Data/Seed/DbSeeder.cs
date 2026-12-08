using Microsoft.EntityFrameworkCore;
using Movies.Core.Entities;

namespace Movies.Data.Seed
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(MovieApiContext context)
        {
            if (await context.Movie.AnyAsync()) return;

            // ---------- Genrer ----------
            var genres = await context.Genre.ToDictionaryAsync(g => g.Name);

            var drama = genres["Drama"];
            var crime = genres["Crime"];
            var action = genres["Action"];
            var sciFi = genres["Sci-Fi"];
            var thriller = genres["Thriller"];
            var comedy = genres["Comedy"];
            var adventure = genres["Adventure"];

            // ---------- Skådespelare ----------
            var timRobbins = new Actor { Name = "Tim Robbins", BirthYear = 1958 };
            var morganFreeman = new Actor { Name = "Morgan Freeman", BirthYear = 1937 };
            var christianBale = new Actor { Name = "Christian Bale", BirthYear = 1974 };
            var heathLedger = new Actor { Name = "Heath Ledger", BirthYear = 1979 };
            var leonardoDiCaprio = new Actor { Name = "Leonardo DiCaprio", BirthYear = 1974 };
            var tomHardy = new Actor { Name = "Tom Hardy", BirthYear = 1977 };
            var elliotPage = new Actor { Name = "Elliot Page", BirthYear = 1987 };
            var samuelLJackson = new Actor { Name = "Samuel L. Jackson", BirthYear = 1948 };
            var johnTravolta = new Actor { Name = "John Travolta", BirthYear = 1954 };
            var umaThurman = new Actor { Name = "Uma Thurman", BirthYear = 1970 };
            var tomHanks = new Actor { Name = "Tom Hanks", BirthYear = 1956 };
            var keanuReeves = new Actor { Name = "Keanu Reeves", BirthYear = 1964 };
            var laurenceFishburne = new Actor { Name = "Laurence Fishburne", BirthYear = 1961 };
            var songKangHo = new Actor { Name = "Song Kang-ho", BirthYear = 1967 };

            // ---------- Filmer ----------
            var movies = new List<Movie>
            {
                new()
                {
                    Title = "The Shawshank Redemption",
                    Year = 1994,
                    Duration = 142,
                    Genres = [drama, crime],
                    Actors = [timRobbins, morganFreeman],
                    MovieDetails = new MovieDetails
                    {
                        Synopsis = "En bankman döms oskyldigt för mord och bygger under årtionden i fängelse upp en vänskap och en plan.",
                        Language = "English",
                        Budget = 25_000_000
                    },
                    Reviews =
                    [
                        new Review { ReviewerName = "Anna", Comment = "Ett mästerverk om hopp.", Rating = 5 },
                        new Review { ReviewerName = "Erik", Comment = "Lite långsam start men fantastiskt slut.", Rating = 4 }
                    ]
                },
                new()
                {
                    Title = "The Dark Knight",
                    Year = 2008,
                    Duration = 152,
                    Genres = [action, crime, drama],
                    Actors = [christianBale, heathLedger, morganFreeman],
                    MovieDetails = new MovieDetails
                    {
                        Synopsis = "Batman ställs inför en kaotisk brottsling som vill pressa Gotham över kanten.",
                        Language = "English",
                        Budget = 185_000_000
                    },
                    Reviews =
                    [
                        new Review { ReviewerName = "Johan", Comment = "Bästa skurken i filmhistorien.", Rating = 5 },
                        new Review { ReviewerName = "Sara", Comment = "Mörk och spännande.", Rating = 5 },
                        new Review { ReviewerName = "Lina", Comment = "Lite för lång för min smak.", Rating = 3 }
                    ]
                },
                new()
                {
                    Title = "Inception",
                    Year = 2010,
                    Duration = 148,
                    Genres = [action, sciFi, thriller],
                    Actors = [leonardoDiCaprio, tomHardy, elliotPage],
                    MovieDetails = new MovieDetails
                    {
                        Synopsis = "En tjuv som stjäl hemligheter ur drömmar får i uppdrag att i stället plantera en idé.",
                        Language = "English",
                        Budget = 160_000_000
                    },
                    Reviews =
                    [
                        new Review { ReviewerName = "Mikael", Comment = "Kräver flera tittningar, värt det.", Rating = 5 },
                        new Review { ReviewerName = "Anna", Comment = "Snyggt men förvirrande.", Rating = 4 }
                    ]
                },
                new()
                {
                    Title = "Pulp Fiction",
                    Year = 1994,
                    Duration = 154,
                    Genres = [crime, drama],
                    Actors = [samuelLJackson, johnTravolta, umaThurman],
                    MovieDetails = new MovieDetails
                    {
                        Synopsis = "Flera berättelser om gangsters, en boxare och ett rånarpar flätas samman i Los Angeles.",
                        Language = "English",
                        Budget = 8_000_000
                    },
                    Reviews =
                    [
                        new Review { ReviewerName = "Erik", Comment = "Dialogen är oslagbar.", Rating = 5 }
                    ]
                },
                new()
                {
                    Title = "Forrest Gump",
                    Year = 1994,
                    Duration = 142,
                    Genres = [drama, comedy],
                    Actors = [tomHanks],
                    MovieDetails = new MovieDetails
                    {
                        Synopsis = "En godhjärtad man råkar befinna sig mitt i flera av 1900-talets stora händelser i USA.",
                        Language = "English",
                        Budget = 55_000_000
                    },
                    Reviews =
                    [
                        new Review { ReviewerName = "Sara", Comment = "Rolig och rörande.", Rating = 5 },
                        new Review { ReviewerName = "Johan", Comment = "Lite sentimental.", Rating = 3 }
                    ]
                },
                new()
                {
                    Title = "Cast Away",
                    Year = 2000,
                    Duration = 143,
                    Genres = [drama, adventure],
                    Actors = [tomHanks],
                    MovieDetails = new MovieDetails
                    {
                        Synopsis = "En FedEx-anställd strandar på en öde ö efter en flygolycka och måste klara sig själv.",
                        Language = "English",
                        Budget = 90_000_000
                    },
                    Reviews =
                    [
                        new Review { ReviewerName = "Lina", Comment = "Wilson förtjänade en Oscar.", Rating = 4 }
                    ]
                },
                new()
                {
                    Title = "The Matrix",
                    Year = 1999,
                    Duration = 136,
                    Genres = [action, sciFi],
                    Actors = [keanuReeves, laurenceFishburne],
                    MovieDetails = new MovieDetails
                    {
                        Synopsis = "En hackare upptäcker att världen han lever i är en simulering och ansluter sig till motståndet.",
                        Language = "English",
                        Budget = 63_000_000
                    },
                    Reviews =
                    [
                        new Review { ReviewerName = "Mikael", Comment = "Förändrade actionfilmen för alltid.", Rating = 5 },
                        new Review { ReviewerName = "Erik", Comment = "Effekterna håller fortfarande.", Rating = 4 }
                    ]
                },
                new()
                {
                    Title = "Parasite",
                    Year = 2019,
                    Duration = 132,
                    Genres = [drama, thriller, comedy],
                    Actors = [songKangHo],
                    MovieDetails = new MovieDetails
                    {
                        Synopsis = "En fattig familj tar sig listigt in i en rik familjs hem, med oväntade följder.",
                        Language = "Korean",
                        Budget = 11_400_000
                    },
                    Reviews =
                    [
                        new Review { ReviewerName = "Anna", Comment = "Skarp samhällssatir.", Rating = 5 },
                        new Review { ReviewerName = "Sara", Comment = "Tog en helt oväntad vändning.", Rating = 5 }
                    ]
                },
                new()
                {
                    Title = "The Revenant",
                    Year = 2015,
                    Duration = 156,
                    Genres = [drama, adventure],
                    Actors = [leonardoDiCaprio, tomHardy],
                    MovieDetails = new MovieDetails
                    {
                        Synopsis = "En pälsjägare lämnas för död i vildmarken och kämpar sig tillbaka för att hämnas.",
                        Language = "English",
                        Budget = 135_000_000
                    },
                    Reviews = []
                }
            };

            context.Movie.AddRange(movies);
            await context.SaveChangesAsync();

        }
    }
}