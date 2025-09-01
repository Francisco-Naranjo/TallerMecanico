
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TallerMecanico.Models.Entidades.Base;

namespace TallerMecanico.Models.Entidades
{
    [Table("Vehiculos")]
    public class VehiculoModel : BaseModel
    {

        [Required, StringLength(50)]
        public string Marca { get; set; } = null!;

        [Required, StringLength(50)]
        public string Modelo { get; set; } = null!;

        [Range(1900, 2100, ErrorMessage = "Año no válido")]
        public int Anio { get; set; }

        [Required, StringLength(20)]
        public string Placa { get; set; } = null!;

        // Relación con Cliente
        public int ClienteModelId { get; set; }
        public ClienteModel ClienteModel { get; set; } = null!;

        // Navegación
        //public ICollection<OrdenTrabajoModel> OrdenesTrabajo { get; set; }
    }
}