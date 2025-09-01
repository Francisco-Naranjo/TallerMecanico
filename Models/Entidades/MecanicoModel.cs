using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TallerMecanico.Models.Entidades.Base;

namespace TallerMecanico.Models.Entidades
{
    [Table("Mecanicos")]
    public class MecanicoModel : BaseModel
    {

        [Required, StringLength(80)]
        public string Nombres { get; set; } = null!;

        [Required, StringLength(80)]
        public string Apellidos { get; set; } = null!;

        [Required, StringLength(100)]
        public string Especialidad { get; set; } = null!;

        [Phone, StringLength(20)]
        public string Telefono { get; set; }

        // Navegación
        //public ICollection<OrdenTrabajoModel> OrdenesTrabajo { get; set; }
    }
}