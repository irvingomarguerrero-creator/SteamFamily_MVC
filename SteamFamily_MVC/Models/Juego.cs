using System.ComponentModel.DataAnnotations;

namespace SteamFamily_MVC.Models
{
    public class Juego
    {
        public int idJuego { get; set; }
        [Required(ErrorMessage = "El {0} es obligatorio")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "El {0} es obligatorio")]
        public string Editor { get; set; }
        [Required(ErrorMessage = "El {0} es obligatorio")]
        [Range(0.01, 9999, ErrorMessage = "El peso debe ser mayor a 0")]
        public decimal? Peso { get; set; }

        public ICollection<Aporte> Aportes { get; set; }
    }
}
