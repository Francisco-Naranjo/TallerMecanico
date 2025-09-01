using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TallerMecanico.Models.Entidades.Base;

namespace TallerMecanico.Models.Entidades
{
    [Table("Servicios")]
    public class ServicioModel : BaseModel
    {
        [Required, StringLength(100)]
        public string Nombre { get; set; } = null!;

        [StringLength(250)]
        public string? Descripcion { get; set; }   // Puede ser null si no se llena

        [Range(0, 10000, ErrorMessage = "Precio inválido")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; }

        // Relación con OrdenTrabajo
        public int OrdenTrabajoModelId { get; set; }
        public OrdenTrabajoModel OrdenTrabajoModel { get; set; } = null!;
    }
}
