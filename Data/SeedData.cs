using FilmMax.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMax.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Zaten film varsa, ekleme
            if (context.Filmler.Any()) return;

            context.Filmler.AddRange(
                new Film
                {
                    Baslik = "Inception",
                    Aciklama = "Gerçeklik ve rüyalar arasında zekice bir yolculuk.",
                    AfişUrl = "/img/inception.jpg",
                    YayinTarihi = new DateTime(2010, 7, 16),
                    Kategori = "Bilim Kurgu"
                },
                new Film
                {
                    Baslik = "Interstellar",
                    Aciklama = "Uzayın derinliklerinde insanlığın kaderi.",
                    AfişUrl = "/img/interstellar.jpg",
                    YayinTarihi = new DateTime(2014, 11, 7),
                    Kategori = "Bilim Kurgu"
                },
                new Film
                {
                    Baslik = "The Godfather",
                    Aciklama = "Suç ve aile bağlarının efsane hikayesi.",
                    AfişUrl = "/img/godfather.jpg",
                    YayinTarihi = new DateTime(1972, 3, 24),
                    Kategori = "Dram"
                },
                new Film
                {
                    Baslik = "La La Land",
                    Aciklama = "Aşk, müzik ve Hollywood’da geçen hayaller.",
                    AfişUrl = "/img/lalaland.jpg",
                    YayinTarihi = new DateTime(2016, 12, 9),
                    Kategori = "Romantik"
                },
                new Film
                {
                    Baslik = "The Dark Knight",
                    Aciklama = "Gotham’ın karanlık koruyucusu ve Joker’in kaosu.",
                    AfişUrl = "/img/darkknight.jpg",
                    YayinTarihi = new DateTime(2008, 7, 18),
                    Kategori = "Aksiyon"
                },
                new Film
                {
                    Baslik = "Spirited Away",
                    Aciklama = "Japon animasyonunun büyülü dünyası.",
                    AfişUrl = "/img/spiritedaway.jpg",
                    YayinTarihi = new DateTime(2001, 7, 20),
                    Kategori = "Animasyon"
                },
                new Film
                {
                    Baslik = "Parasite",
                    Aciklama = "Sınıf ayrımı üzerine sürükleyici bir Güney Kore filmi.",
                    AfişUrl = "/img/parasite.jpg",
                    YayinTarihi = new DateTime(2019, 5, 30),
                    Kategori = "Gerilim"
                },
                new Film
                {
                    Baslik = "Barbie",
                    Aciklama = "Pembe dünyadan gerçekliğe adım atan bir yolculuk.",
                    AfişUrl = "/img/barbie.jpg",
                    YayinTarihi = new DateTime(2023, 7, 21),
                    Kategori = "Komedi"
                },
                new Film
                {
                    Baslik = "Dune",
                    Aciklama = "Çölde geçen destansı bir uzay hikayesi.",
                    AfişUrl = "/img/dune.jpg",
                    YayinTarihi = new DateTime(2021, 10, 22),
                    Kategori = "Bilim Kurgu"
                }
            );

            context.SaveChanges();
        }
    }
}
