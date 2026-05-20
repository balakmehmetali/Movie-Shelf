using System.ComponentModel.DataAnnotations;

namespace MovieArchive.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Film adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Film adı en fazla 100 karakter olabilir.")]
        [Display(Name = "Film Adı")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür zorunludur.")]
        [Display(Name = "Tür")]
        public string Genre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yönetmen zorunludur.")]
        [Display(Name = "Yönetmen")]
        public string Director { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yayın yılı zorunludur.")]
        [Range(1888, 2100, ErrorMessage = "Geçerli bir yayın yılı giriniz (1888-2100).")]
        [Display(Name = "Yayın Yılı")]
        public int ReleaseYear { get; set; }

        [Required(ErrorMessage = "Puan zorunludur.")]
        [Range(1, 10, ErrorMessage = "Puan 1 ile 10 arasında olmalıdır.")]
        [Display(Name = "Puan")]
        public decimal Rating { get; set; }

        [Display(Name = "Afiş Resmi")]
        public string? PosterImagePath { get; set; }
    }
}
