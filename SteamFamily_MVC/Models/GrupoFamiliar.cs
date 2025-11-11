using System.ComponentModel.DataAnnotations;
namespace SteamFamily_MVC.Models
{
    public class GrupoFamiliar
    {
        public int idGrupo { get; set; }

        [Required(ErrorMessage = "El {0} es obligatorio")]
        public string Nombre { get; set; }

        public ICollection<Miembro> Miembros { get; set; }
    }
}
