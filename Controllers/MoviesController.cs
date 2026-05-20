using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieArchive.Data;
using MovieArchive.Models;
using System.IO;

namespace MovieArchive.Controllers
{
    public class MoviesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public MoviesController(AppDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        // GET: Movies
        public async Task<IActionResult> Index(string searchString, string movieGenre)
        {
            if (_context.Movies == null)
            {
                return Problem("Entity set 'AppDbContext.Movies'  is null.");
            }

            // Use LINQ to get list of genres.
            IQueryable<string> genreQuery = from m in _context.Movies
                                            orderby m.Genre
                                            select m.Genre;

            var movies = from m in _context.Movies
                         select m;

            if (!string.IsNullOrEmpty(searchString))
            {
                movies = movies.Where(s => s.Title!.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(movieGenre))
            {
                movies = movies.Where(x => x.Genre == movieGenre);
            }

            ViewBag.Genres = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await genreQuery.Distinct().ToListAsync());
            ViewBag.CurrentFilter = searchString;
            ViewBag.CurrentGenre = movieGenre;

            return View(await movies.ToListAsync());
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Genre,Director,ReleaseYear,Rating")] Movie movie, IFormFile? posterFile)
        {
            if (ModelState.IsValid)
            {
                if (posterFile != null)
                {
                    string wwwRootPath = _hostEnvironment.WebRootPath;
                    string fileName = Path.GetFileNameWithoutExtension(posterFile.FileName);
                    string extension = Path.GetExtension(posterFile.FileName);
                    string uniqueFileName = fileName + "_" + Guid.NewGuid().ToString().Substring(0, 4) + extension;
                    string path = Path.Combine(wwwRootPath, "images", "posters", uniqueFileName);

                    Directory.CreateDirectory(Path.Combine(wwwRootPath, "images", "posters"));

                    using (var fileStream = new FileStream(path, FileMode.Create))
                    {
                        await posterFile.CopyToAsync(fileStream);
                    }

                    movie.PosterImagePath = "/images/posters/" + uniqueFileName;
                }

                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Movies == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            return View(movie);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Genre,Director,ReleaseYear,Rating,PosterImagePath")] Movie movie, IFormFile? posterFile)
        {
            if (id != movie.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (posterFile != null)
                    {
                        string wwwRootPath = _hostEnvironment.WebRootPath;
                        string fileName = Path.GetFileNameWithoutExtension(posterFile.FileName);
                        string extension = Path.GetExtension(posterFile.FileName);
                        string uniqueFileName = fileName + "_" + Guid.NewGuid().ToString().Substring(0, 4) + extension;
                        string path = Path.Combine(wwwRootPath, "images", "posters", uniqueFileName);

                        Directory.CreateDirectory(Path.Combine(wwwRootPath, "images", "posters"));

                        using (var fileStream = new FileStream(path, FileMode.Create))
                        {
                            await posterFile.CopyToAsync(fileStream);
                        }
                        
                        // Delete old image if it exists
                        if (!string.IsNullOrEmpty(movie.PosterImagePath))
                        {
                            var oldImagePath = Path.Combine(wwwRootPath, movie.PosterImagePath.TrimStart('/'));
                            if (System.IO.File.Exists(oldImagePath))
                            {
                                System.IO.File.Delete(oldImagePath);
                            }
                        }

                        movie.PosterImagePath = "/images/posters/" + uniqueFileName;
                    }

                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Movies == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Movies == null)
            {
                return Problem("Entity set 'AppDbContext.Movies'  is null.");
            }
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                // Delete image
                if (!string.IsNullOrEmpty(movie.PosterImagePath))
                {
                    var imagePath = Path.Combine(_hostEnvironment.WebRootPath, movie.PosterImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.Movies.Remove(movie);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovieExists(int id)
        {
          return (_context.Movies?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
