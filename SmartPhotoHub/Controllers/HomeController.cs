using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartPhotoHub.Data;
using SmartPhotoHub.Models;
using SmartPhotoHub.Services;

namespace SmartPhotoHub.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    private readonly VisionService _vision;
    private readonly IWebHostEnvironment _env;

    public HomeController(AppDbContext db, VisionService vision, IWebHostEnvironment env)
    {
        _db = db;
        _vision = vision;
        _env = env;
    }

    public async Task<IActionResult> Index(string? q, string? tag)
    {
        IQueryable<Photo> query = _db.Photos.Include(p => p.Tags);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(p =>
                p.Caption.ToLower().Contains(term) ||
                p.Tags.Any(t => t.Name.Contains(term))
            );
        }

        if (!string.IsNullOrWhiteSpace(tag))
        {
            var tagTerm = tag.Trim().ToLower();
            query = query.Where(p => p.Tags.Any(t => t.Name == tagTerm));
        }

        var photos = await query
            .OrderByDescending(p => p.UploadedAt)
            .ToListAsync();

        ViewBag.Q = q;
        ViewBag.Tag = tag;

        return View(photos);
    }

    [HttpGet]
    public IActionResult Upload() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            ModelState.AddModelError("", "Будь ласка, оберіть файл для завантаження.");
            return View();
        }

        var allowed = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!allowed.Contains(ext))
        {
            ModelState.AddModelError("", "Підтримуються лише зображення: JPG, PNG, GIF, WEBP.");
            return View();
        }

        var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsDir);

        var uniqueName = $"{Guid.NewGuid()}{ext}";
        var fullPath = Path.Combine(uploadsDir, uniqueName);

        await using (var fs = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(fs);
        }

        string caption;
        IReadOnlyList<string> tags;

        await using (var stream = file.OpenReadStream())
        {
            (caption, tags) = await _vision.AnalyzeAsync(stream);
        }

        var photo = new Photo
        {
            UrlPath = $"/uploads/{uniqueName}",
            Caption = caption,
            UploadedAt = DateTime.UtcNow,
            Tags = tags.Select(t => new PhotoTag { Name = t }).ToList()
        };

        _db.Photos.Add(photo);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Фото завантажено! AI знайшов {tags.Count} тегів.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var photo = await _db.Photos.FindAsync(id);
        if (photo != null)
        {
            var filePath = Path.Combine(_env.WebRootPath, photo.UrlPath.TrimStart('/'));
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);

            _db.Photos.Remove(photo);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}