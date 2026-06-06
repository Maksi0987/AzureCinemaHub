using AzureCinemaHub.Models;
using AzureCinemaHub.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace AzureCinemaHub.Controllers
{
    public class MoviesController : Controller
    {
        private readonly CinemaDbContext _context;
        private readonly IBlobService _blobService;
        private readonly ILogger<MoviesController> _logger;

        public MoviesController(CinemaDbContext context, IBlobService blobService, ILogger<MoviesController> logger)
        {
            _context = context;
            _blobService = blobService;
            _logger = logger;
        }

   
        public async Task<IActionResult> Index()
        {
            return View(await _context.Movies.ToListAsync());
        }

        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies.FirstOrDefaultAsync(m => m.Id == id);
            
            if (movie == null)
            {
                _logger.LogWarning("Спроба доступу до фільму, якого не існує. ID: {Id}", id);
                return NotFound();
            }

            try
            {
               
                ViewBag.SasVideoUrl = _blobService.GenerateSasToken(movie.BlobFileName);
                return View(movie);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Помилка SAS-токена для файлу {FileName}", movie.BlobFileName);
                return View("Error");
            }
        }

      
        public IActionResult Create()
        {
            return View();
        }

    
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie, IFormFile videoFile)
        {
            if (videoFile == null || videoFile.Length == 0)
            {
                ModelState.AddModelError("", "Будь ласка, завантажте відеофайл .mp4");
                return View(movie);
            }

            try
            {
                string blobName = await _blobService.UploadVideoAsync(videoFile);
                movie.BlobFileName = blobName;
                movie.CreatedAt = DateTime.UtcNow;

                _context.Add(movie);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Успішно завантажено фільм: {Title}", movie.Title);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Помилка завантаження файлу в Blob для фільму {Title}", movie.Title);
                ModelState.AddModelError("", "Помилка збереження у хмару.");
                return View(movie);
            }
        }
    }
}