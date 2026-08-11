
namespace Example2_Mini
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "Movie API v1");
                    // Optional: Sets Swagger UI as the root launch page (localhost:7245/)
                    options.RoutePrefix = string.Empty;
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            var movies = new List<Movie>
            {
                new Movie { Id = 1, Title = "The Odyssey", Genre = "Epic/Drama", Rating = 8.7 },
                new Movie { Id = 2, Title = "Super Troopers 3", Genre = "Comedy", Rating = 6.4 },
                new Movie { Id = 3, Title = "The End of Oak Street", Genre = "Horror", Rating = 7.1 },
                new Movie { Id = 4, Title = "Spider man brand new day", Genre = "Def Horror", Rating = 12.1 },
            };

            app.MapGet("/movies", () =>
            Results.Ok(movies));

            app.MapGet("/movies/{id:int}", (int id) =>
            {
                var movie = movies.FirstOrDefault(m => m.Id == id);
                if (movie == null)
                {
                    return Results.NotFound();
                }
                else
                {
                    return Results.Ok(movie);
                }
            });

            app.MapPost("/movies", (Movie newMovie) =>
            {

                if (movies.Count > 0)
                {
                    newMovie.Id = movies.Max(m => m.Id) + 1;
                }
                else
                {
                    newMovie.Id = 1;
                }
                 movies.Add(newMovie);
                return Results.Created($"/movies/{newMovie.Id}", newMovie);
            });

            app.MapPut("/movies/{id:int}", (int id, Movie updatedMovie) =>
            {
                var movie = movies.FirstOrDefault(m => m.Id == id);
                if (movie == null)
                {
                    return Results.NoContent();
                }
                else
                {
                    movie.Title = updatedMovie.Title;
                    movie.Genre = updatedMovie.Genre;
                    movie.Rating = updatedMovie.Rating;
                    return Results.Ok(movie);
                }
            });

            app.MapDelete("/movies/{id:int}", (int id) =>
            {
                var movie = movies.FirstOrDefault(m => m.Id == id);
                if (movie is null) return Results.NotFound();
                movies.Remove(movie);
                return Results.Ok(movie);
            });

            app.Run();
        }
    }
}
