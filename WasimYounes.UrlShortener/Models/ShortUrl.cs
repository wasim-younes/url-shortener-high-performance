using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WasimYounes.UrlShortener.Models
{
    [Table("ShortUrls")]
    public class ShortUrl
    {

        /// <summary>
        /// Внутренний идентификатор
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Длинный URL
        /// </summary>
        [Required]
        [RegularExpression(@"^([\w\d\-_]+\.)+[\w\d\-_]+(\/.*)?$", ErrorMessage = "Please enter a valid domain")]
        public string LongUrl { get; set; } = string.Empty;

        /// <summary>
        /// Сокращенный URL
        /// </summary>
        [Required]
        public string ShortCode { get; set; } = string.Empty;

        /// <summary>
        /// Дата создания
        /// </summary>
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Количество переходовW
        /// </summary>
        public int ClickCount { get; set; } = 0;

    }
}
