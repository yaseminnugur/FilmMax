using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FilmMax.Models
{
    public class Vote
    {
        public int Id { get; set; }

        [Required]
        public int FilmId { get; set; }

        [Range(1, 5)]
        public int Puan { get; set; }

        [ForeignKey("FilmId")]
        public Film Film { get; set; }
    }
}