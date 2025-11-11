
using System.ComponentModel.DataAnnotations;
namespace SteamFamily_MVC.Models
{
    public class Aporte
    {
        public int idAporte { get; set; }
        [Required(ErrorMessage = "El {0} es obligatorio")]
        public DateTime FechaDeAdquisicion { get; set; }
        public int idMiembro {  get; set; }
        public int idJuego {  get; set; }

        public Juego Juego { get; set; }
        public Miembro Miembro { get; set; }

    }
}
