using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TallerMecanico.Models.Entidades.Base;

namespace TallerMecanico.Models.Entidades
{
    [Table("OrdenesTrabajo")]
    public class OrdenTrabajoModel : BaseModel
    {

        [DataType(DataType.Date)]
        public DateTime FechaIngreso { get; set; } = DateTime.Now;

        [DataType(DataType.Date)]
        public DateTime? FechaEntrega { get; set; }

        [Required, StringLength(50)]
        public string Estado { get; set; } = "Pendiente";

        // Relación con Vehículo
        public int VehiculoModelId { get; set; }
        public VehiculoModel VehiculoModel { get; set; } = null!;

        // Relación con Mecánico
        public int MecanicoModelId { get; set; }
        public MecanicoModel MecanicoModel { get; set; } = null!;

        // Navegación
       // public ICollection<ServicioModel> Servicios { get; set; }
    }
}