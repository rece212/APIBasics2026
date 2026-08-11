using Example_3_Controlers.Model;
using Microsoft.AspNetCore.Mvc;

namespace Example_3_Controlers.Controllers
{ 
    [ApiController]
    [Route("api/[controller]")]// the route is api/movies
    public class MoviesController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Movie>> GetAll()
        {
            return Ok(MoviesContext.Movies);
        }

        [HttpGet("{id:int}")]
        public ActionResult<Movie> GetbyID(int id)
        {
            var movie = MoviesContext.Movies.FirstOrDefault(m => m.Id == id);
            if (movie is null)
            {
                return NotFound();
            }
            return Ok(movie);
        }
        [HttpPost]
        public ActionResult<Movie> CreateANewSpiddy([FromBody] Movie newMovie)
        {
            if (MoviesContext.Movies.Count > 0)
            {
                newMovie.Id = MoviesContext.Movies.Max(m => m.Id) + 1;
            }
            else
            {
                newMovie.Id = 1;
            }
            MoviesContext.Movies.Add(newMovie);
            return CreatedAtAction(nameof(GetbyID), new { id = newMovie.Id }, newMovie);
        }
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] Movie updatedMovie)
        {
            var existingMovie = MoviesContext.Movies.FirstOrDefault(m => m.Id == id);
            if (existingMovie is null)
            {
                return NotFound();
            }

            existingMovie.Title = updatedMovie.Title;
            existingMovie.Genre = updatedMovie.Genre;
            existingMovie.Rating = updatedMovie.Rating;

            return NoContent();
        }
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var movie = MoviesContext.Movies.FirstOrDefault(m => m.Id == id);
            if (movie is null)
            {
                return NotFound();
            }

            MoviesContext.Movies.Remove(movie);
            return Ok(movie);
        }




    }
}
