using System.ComponentModel.DataAnnotations;

namespace FilmMax.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        public string KullaniciAdi { get; set; }

        [Required]
        public string Sifre { get; set; }
    }
}