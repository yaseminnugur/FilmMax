using System.ComponentModel.DataAnnotations;

namespace FilmMax.Models
{
    public class Favorite
    {
        public int Id { get; set; }

        [Required]
        public int FilmId { get; set; }

        public Film Film { get; set; } // Navigation

        // Şimdilik kullanıcı sistemi olmadan yapıyoruz,
        // sonradan UserId ekleyebiliriz.
    }
}