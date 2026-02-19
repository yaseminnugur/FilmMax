// Models/User.cs
using System.ComponentModel.DataAnnotations;

namespace FilmMax.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string KullaniciAdi { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Sifre { get; set; }
    }
}