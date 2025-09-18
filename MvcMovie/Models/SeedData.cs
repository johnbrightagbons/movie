// Import required namespaces for EF Core, Dependency Injection, and MvcMovie data access
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;

namespace MvcMovie.Models
{
    // A static class so it can be called without creating an object
    public static class SeedData
    {
        // This method initializes the database with seed data
        public static void Initialize(IServiceProvider serviceProvider)
        {
            // Create a new database context using dependency injection
            using (var context = new MvcMovieContext(
                serviceProvider.GetRequiredService<
                    DbContextOptions<MvcMovieContext>>()))
            {
                // ✅ Check if any movies already exist in the DB
                if (context.Movie.Any())
                {
                    return;   // If yes, stop here (DB already seeded)
                }

                // ✅ Add initial movie records
                context.Movie.AddRange(
                    new Movie
                    {
                        Title = "When Harry Met Sally",
                        ReleaseDate = DateTime.Parse("1989-2-12"),
                        Genre = "Romantic Comedy",
                        Rating = "R",
                        Price = 7.99M
                    },
                    new Movie
                    {
                        Title = "Ghostbusters ",
                        ReleaseDate = DateTime.Parse("1984-3-13"),
                        Genre = "Comedy",
                        Rating = "R",
                        Price = 8.99M
                    },
                    new Movie
                    {
                        Title = "Ghostbusters 2",
                        ReleaseDate = DateTime.Parse("1986-2-23"),
                        Genre = "Comedy",
                        Rating = "R",
                        Price = 9.99M
                    },
                    new Movie
                    {
                        Title = "Rio Bravo",
                        ReleaseDate = DateTime.Parse("1959-4-15"),
                        Genre = "Western",
                        Rating = "R",
                        Price = 3.99M

                    },




                    // <-- My Favourite movies (add at least 3) -->
                    new Movie
                    {
                        Title = "The Shawshank Redemption",
                        ReleaseDate = DateTime.Parse("1994-09-23"),
                        Genre = "Drama",
                        Rating = "R",
                        Price = 10.99M
                    },
                    new Movie
                    {
                        Title = "Inception",
                        ReleaseDate = DateTime.Parse("2010-07-16"),
                        Genre = "Sci-Fi",
                        Rating = "R",
                        Price = 9.99M
                    },
                    new Movie
                    {
                        Title = "The Dark Knight",
                        ReleaseDate = DateTime.Parse("2008-07-18"),
                        Genre = "Action",
                        Rating = "R",
                        Price = 11.99M
                    }
                );

                // ✅ Save the changes to the database
                context.SaveChanges();
            }
        }
    }
}
