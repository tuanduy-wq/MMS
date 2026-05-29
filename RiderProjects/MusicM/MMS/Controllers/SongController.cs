using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using MMS.Data;
using MMS.Models;

namespace MMS.Controllers;

public class SongController : Controller
{
    private readonly AppDbContext _context;
    private readonly Cloudinary _cloudinary;
    public SongController(AppDbContext context, IConfiguration configuration)
    {
        _context = context;

        var account = new Account(
            configuration["CloudinarySettings:CloudName"],
            configuration["CloudinarySettings:ApiKey"],
            configuration["CloudinarySettings:ApiSecret"]
        );
        _cloudinary = new Cloudinary(account);
    }
    public async Task<IActionResult> Index(string searchTerm, int page = 1)
    {
        int pageSize = 10;
        
        var query = _context.Songs
            .Include(s => s.Singer)
            .Include(s => s.Composer)
            .Where(s => s.Status == 1);

        if (!string.IsNullOrEmpty(searchTerm))
        {
            query = query.Where(s => s.Title.Contains(searchTerm));
        }

        var totalItems = await query.CountAsync();
        var songs = await query
            .OrderByDescending(s => s.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
        ViewBag.CurrentSearchTerm = searchTerm;

        return View(songs);
    }
    public async Task<IActionResult> Details(int id)
    {
        var song = await _context.Songs
            .Include(s => s.Singer)
            .Include(s => s.Composer)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (song == null || song.Status == 0)
        {
            return NotFound();
        }

        return View(song);
    }
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var song = await _context.Songs.FindAsync(id);
        if (song == null)
        {
            return Json(new { success = false, message = "Track not found." });
        }

        song.Status = 0;
        song.UpdatedAt = DateTime.Now;

        _context.Update(song);
        await _context.SaveChangesAsync();

        return Json(new { success = true, message = $"'{song.Title}' has been successfully removed!" });
    }
    public async Task<IActionResult> Create()
    {
        var viewModel = new SongFormViewModel
        {
            SingerOptions = await _context.Singers.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name }).ToListAsync(),
            ComposerOptions = await _context.Composers.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToListAsync()
        };
        return View(viewModel);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SongFormViewModel model)
    {
        if (model.ReleaseDate > DateTime.Today)
        {
            ModelState.AddModelError("ReleaseDate", "Release date cannot be set in a future timeframe.");
        }

        if (ModelState.IsValid)
        {
            string uploadedUrl = "https://res.cloudinary.com/dylt56cwy/image/upload/samples/animals/reindeer";
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                using var stream = model.ImageFile.OpenReadStream();
                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(model.ImageFile.FileName, stream),
                    Folder = "mms_covers",
                    Transformation = new Transformation().Width(500).Height(500).Crop("fill")
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                if (uploadResult.SecureUrl != null)
                {
                    uploadedUrl = uploadResult.SecureUrl.ToString();
                }
            }

            var song = new Song
            {
                Title = model.Title,
                Lyrics = model.Lyrics,
                ThumbnailUrl = uploadedUrl,
                Mp3Link = model.Mp3Link,
                ReleaseDate = model.ReleaseDate,
                SingerId = model.SingerId,
                ComposerId = model.ComposerId,
                Status = 1,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _context.Add(song);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        model.SingerOptions = await _context.Singers.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name }).ToListAsync();
        model.ComposerOptions = await _context.Composers.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToListAsync();
        return View(model);
    }
    public async Task<IActionResult> Edit(int id)
    {
        var song = await _context.Songs.FindAsync(id);
        if (song == null || song.Status == 0) return NotFound();

        var viewModel = new SongFormViewModel
        {
            Id = song.Id,
            Title = song.Title,
            Lyrics = song.Lyrics,
            ExistingThumbnailUrl = song.ThumbnailUrl,
            Mp3Link = song.Mp3Link,
            ReleaseDate = song.ReleaseDate,
            SingerId = song.SingerId,
            ComposerId = song.ComposerId,
            SingerOptions = await _context.Singers.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name }).ToListAsync(),
            ComposerOptions = await _context.Composers.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToListAsync()
        };
        return View(viewModel);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SongFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (model.ReleaseDate > DateTime.Today)
        {
            ModelState.AddModelError("ReleaseDate", "Release date cannot be set in a future timeframe.");
        }

        if (ModelState.IsValid)
        {
            var song = await _context.Songs.FindAsync(id);
            if (song == null || song.Status == 0) return NotFound();

            song.Title = model.Title;
            song.Lyrics = model.Lyrics;
            song.Mp3Link = model.Mp3Link;
            song.ReleaseDate = model.ReleaseDate;
            song.SingerId = model.SingerId;
            song.ComposerId = model.ComposerId;
            song.UpdatedAt = DateTime.Now;
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                using var stream = model.ImageFile.OpenReadStream();
                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(model.ImageFile.FileName, stream),
                    Folder = "mms_covers",
                    Transformation = new Transformation().Width(500).Height(500).Crop("fill")
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                if (uploadResult.SecureUrl != null)
                {
                    song.ThumbnailUrl = uploadResult.SecureUrl.ToString();
                }
            }

            _context.Update(song);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        model.SingerOptions = await _context.Singers.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name }).ToListAsync();
        model.ComposerOptions = await _context.Composers.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToListAsync();
        return View(model);
    }
}