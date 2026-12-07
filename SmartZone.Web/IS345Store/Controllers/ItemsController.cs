using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IS345Store.Data;
using IS345Store.Models;

namespace IS345Store.Controllers
{
    public class ItemsController : Controller
    {
        private readonly ApplicationContext _context;
        private readonly IWebHostEnvironment _env;

        public ItemsController(ApplicationContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private bool IsAdmin => HttpContext.Session.GetString("Role") == "admin";

        public async Task<IActionResult> Index()
        {
            ViewBag.IsAdmin = IsAdmin;
            return View(await _context.items.ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var item = await _context.items.FindAsync(id);
            return item == null ? NotFound() : View(item);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin) return Forbid();
            return View(new items());
        }

        private async Task SaveImage(items item, IFormFile? image)
        {
            if (image == null || image.Length == 0) return;

            var ext = Path.GetExtension(image.FileName).ToLowerInvariant();
            if (!new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(ext) || image.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("image", "Choose a JPG, PNG or WebP image under 5 MB.");
                return;
            }

            var webRoot = _env.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRoot))
                webRoot = Path.Combine(_env.ContentRootPath, "wwwroot");

            var imagesFolder = Path.Combine(webRoot, "images");
            Directory.CreateDirectory(imagesFolder);
            var filename = Guid.NewGuid().ToString("N") + ext;

            using var stream = System.IO.File.Create(Path.Combine(imagesFolder, filename));
            await image.CopyToAsync(stream);
            item.imgfile = filename;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(items item, IFormFile? image)
        {
            if (!IsAdmin) return Forbid();
            item.Id = 0;
            item.imgfile = null;

            if (ModelState.IsValid) await SaveImage(item, image);
            if (!ModelState.IsValid) return View(item);

            _context.items.Add(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin) return Forbid();
            var item = await _context.items.FindAsync(id);
            return item == null ? NotFound() : View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, items item, IFormFile? image)
        {
            if (!IsAdmin) return Forbid();
            var old = await _context.items.FindAsync(id);
            if (old == null) return NotFound();

            item.Id = id;
            item.imgfile = old.imgfile;
            if (ModelState.IsValid) await SaveImage(item, image);
            if (!ModelState.IsValid) return View(item);

            _context.Entry(old).CurrentValues.SetValues(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin) return Forbid();
            var item = await _context.items.FindAsync(id);
            return item == null ? NotFound() : View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin) return Forbid();
            var item = await _context.items.FindAsync(id);
            if (item != null)
            {
                _context.items.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> list()
        {
            return View(await _context.items.OrderBy(i => i.category).ToListAsync());
        }

        public async Task<IActionResult> Dashboard()
        {
            if (!IsAdmin) return Forbid();
            var data = await _context.items.ToListAsync();
            ViewBag.Total = data.Count;
            ViewBag.Sold = await _context.orderline.SumAsync(o => (int?)o.itemquant) ?? 0;
            return View(data);
        }
    }
}
