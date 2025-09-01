using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TallerMecanico.Models.Entidades.Base;

namespace TallerMecanico.Models.Entidades   
{
    [Table("Clientes")]
    public class ClienteModel : BaseModel
    {
        [Required, StringLength(80)]
        public string Nombres { get; set; } = null!;
        [Required, StringLength(80)]
        public string Apellidos { get; set; } = null!;
        
        [Required]
        [Phone]
        [StringLength(20)]
        public string Telefono { get; set; } = null!;

        [EmailAddress(ErrorMessage = "El formato no corresponde a correo electronico")]
        [Required(ErrorMessage = "El campo es Requerido")]
        public string Email { get; set; }

        // Navegación 
        //public ICollection<VehiculoModel> Vehiculos { get; set; }
    }
}