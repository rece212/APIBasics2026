namespace Example_3_Controlers.Model
{
    public class MoviesContext
    {
        public static List<Movie> Movies = new()
    {
        new Movie { Id = 1, Title = "The End of Oak Street", Genre = "Sci-fi/Adventure", Rating = 7.1 },
        new Movie { Id = 2, Title = "Onslaught", Genre = "Action", Rating = 7.8 },
        new Movie { Id = 3, Title = "The Dog Stars", Genre = "Sci-Fi/Drama", Rating = 8.2 }
    };
    }
}
