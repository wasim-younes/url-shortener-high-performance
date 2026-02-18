# High-Performance URL Shortener

This is a technical task submission developed by **Wasim Younes**. The project focuses on high-throughput architecture and clean, maintainable code.

## 🚀 Quick Start
1. **Database:** Update the `DefaultConnection` in `appsettings.json` with your MariaDB/MySQL credentials.
2. **Launch:** Press **F5** in Visual Studio.
   - The app uses `db.Database.Migrate()` to automatically build the database and tables on the first run.

## 🛠️ Technical Highlights
- **10k RPS Optimization:** Used `string.Create` and `Span<char>` for token generation to minimize heap allocations and reduce GC pressure.
- **Data Integrity:** MariaDB with a **Unique Index** on short codes for $O(\log n)$ lookup speeds.
- **Security:** Cryptographically secure token generation using `RandomNumberGenerator`.
- **Smart UX:** - Automatic `https://` protocol correction.
  - Dashboard auto-refresh using `visibilitychange` to update click counts in real-time.

## 📂 Project Structure
- **Services:** Core logic for shortening and performance optimization.
- **Controllers:** MVC pattern with Post-Redirect-Get logic.
- **Migrations:** Ready-to-use database blueprints.
