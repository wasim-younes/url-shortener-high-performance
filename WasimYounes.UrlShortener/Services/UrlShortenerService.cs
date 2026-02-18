using Microsoft.EntityFrameworkCore;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using WasimYounes.UrlShortener.Data;
using WasimYounes.UrlShortener.Models;

namespace WasimYounes.UrlShortener.Services
{
    public class UrlShortenerService
    {
        private readonly ApplicationDbContext _context;
        // Using a custom alphabet to exclude confusing characters(0/O, 1/l/I)
        // to improve User Experience (UX) and readability.
        private const string Alphabet = "abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        public UrlShortenerService(ApplicationDbContext context) => _context = context;

        /// <summary>
        /// Main entry point for URL shortening logic.
        /// Handles database persistence and rare collision scenarios.
        /// </summary>
        public async Task<ShortUrl> ShortenUrlAsync(string longUrl)
        {
            // We use a 'while' loop instead of recursion to prevent StackOverflow risks 
            // and optimize memory performance in high-load scenarios (10k RPS).
            while (true)
            {
                var code = GenerateToken(6);
                var entity = new ShortUrl
                {
                    LongUrl = longUrl,
                    ShortCode = code,
                    CreatedDate = DateTime.UtcNow
                };

                try
                {
                    _context.ShortUrls.Add(entity);

                    // The primary bottleneck in high-load systems is the DB write.
                    // This triggers the unique constraint check in MariaDB.
                    await _context.SaveChangesAsync();
                    return entity;
                }
                catch (DbUpdateException)
                {
                    // Detaching the failed entity is mandatory to clear the EF Change Tracker state.
                    // This allows the next loop iteration to start with a fresh context state.
                    _context.Entry(entity).State = EntityState.Detached;
                    // Note: With 38 billion possible combinations, the probability of 
                    // multiple consecutive collisions is statistically negligible.
                }
            }
        }
        /// <summary>
        /// Generates a cryptographically secure random token.
        /// Optimized with string.Create to avoid heap fragmentation.
        /// </summary>
        private string GenerateToken(int length)
        {
            // 'string.Create' is used to minimize GC Pressure by allocating memory once.
            // This prevents heap fragmentation during high-throughput requests (10k RPS).
            return string.Create(length, Alphabet, (chars, auth) =>
            {
                for (int i = 0; i < chars.Length; i++)
                {
                    // Using RandomNumberGenerator for thread-safe, non-deterministic 
                    // secure random generation, superior to standard System.Random.
                    chars[i] = auth[RandomNumberGenerator.GetInt32(auth.Length)];
                }
            });
        }
    }
}