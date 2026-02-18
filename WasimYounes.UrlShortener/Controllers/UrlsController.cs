using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WasimYounes.UrlShortener.Data;
using WasimYounes.UrlShortener.Models;
using WasimYounes.UrlShortener.Services;

namespace WasimYounes.UrlShortener.Controllers
{
    public class UrlsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UrlShortenerService _shortenerService;
        public UrlsController(ApplicationDbContext context, UrlShortenerService shortenerService)
        {
            _context = context;
            _shortenerService = shortenerService;
        }
        // GET: /Urls
        public async Task<IActionResult> Index()
        {
            // .AsNoTracking() improves performance and reduces memory usage (GC Pressure)
            var urls = await _context.ShortUrls
                .AsNoTracking()
                .OrderByDescending(u => u.CreatedDate)
                .ToListAsync();

            return View(urls);
        }
        // POST: /Urls/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string longUrl)
        {
            if (string.IsNullOrEmpty(longUrl)) return BadRequest();
            // Fix the URL before saving
            var fixedUrl = EnsureAbsoluteUrl(longUrl);
            // The Service handles the generation, collision check, and DB write.
            await _shortenerService.ShortenUrlAsync(fixedUrl);

            return RedirectToAction(nameof(Index));
        }
        // GET: /r/{code}
        [Route("r/{code}")]
        public async Task<IActionResult> RedirectTo(string code)
        {
            // We search by ShortCode. Because of the Unique Index we added in OnModelCreating,
            // this search is O(1) or O(log n) speed—nearly instant.
            var urlData = await _context.ShortUrls
                .FirstOrDefaultAsync(u => u.ShortCode == code);

            if (urlData == null) return NotFound();

            // Increment click count (Analytics)
            urlData.ClickCount++;
            await _context.SaveChangesAsync();

            // 302 Redirect is better than 301 here so we can keep counting clicks accurately
            return Redirect(urlData.LongUrl);
        }
        // GET: /Urls/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var urlData = await _context.ShortUrls.FindAsync(id);
            if (urlData == null) return NotFound();

            return View(urlData);
        }
        // POST: /Urls/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,LongUrl,ShortCode,CreatedDate,ClickCount")] ShortUrl urlData)
        {
            if (id != urlData.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Fix the URL inside the model object
                    urlData.LongUrl = EnsureAbsoluteUrl(urlData.LongUrl);
                    _context.Update(urlData);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UrlExists(urlData.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(urlData);
        }

        private bool UrlExists(int id) => _context.ShortUrls.Any(e => e.Id == id);

        // GET: /Urls/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var urlData = await _context.ShortUrls
                .AsNoTracking() // Performance boost for read-only view
                .FirstOrDefaultAsync(m => m.Id == id);

            if (urlData == null) return NotFound();

            return View(urlData);
        }
        // POST: /Urls/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var urlData = await _context.ShortUrls.FindAsync(id);
            if (urlData != null)
            {
                _context.ShortUrls.Remove(urlData);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
        private string EnsureAbsoluteUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return url;

            // Check if it's already a full link
            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                return "https://" + url;
            }
            return url;
        }
    }
}
