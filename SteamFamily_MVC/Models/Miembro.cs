using System.ComponentModel.DataAnnotations;

namespace SteamFamily_MVC.Models
{
    public class Miembro
    {
        [Required(ErrorMessage = "El {0} es obligatorio")]
        public int idMiembro { get; set; }
        [Required(ErrorMessage = "El {0} es obligatorio")]
        public string Nombre {  get; set; }
        [Required(ErrorMessage = "El {0} es obligatorio")]
        public string ApePat {  get; set; }
        [Required(ErrorMessage = "El {0} es obligatorio")]
        public string ApeMat { get; set; }
        [Required(ErrorMessage = "El {0} es obligatorio")]
        public string Usuario { get; set; }
        [Required(ErrorMessage = "El {0} es obligatorio")]
        public string CodigoSteam { get; set; }
        public int idGrupo { get; set; }
        public GrupoFamiliar GrupoFamiliar { get; set; }
        public ICollection<Aporte> Aportes { get; set; }

    }
}
