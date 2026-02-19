using System;
using System.ComponentModel.DataAnnotations;

namespace FilmMax.Models
{
    public class Film
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Baslik { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        public string AfişUrl { get; set; }
        
        


        public DateTime YayinTarihi { get; set; }

        public string Kategori { get; set; }

        public double OrtalamaPuan { get; set; } = 0;

        public int OySayisi { get; set; } = 0;
    }
}