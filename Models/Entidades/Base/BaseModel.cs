namespace TallerMecanico.Models.Entidades.Base
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

        public class BaseModel
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

            public int Id { get; set; }
            [Column(TypeName ="datetime2")]
            public DateTime FechaCreacion { get; set; } = DateTime.Now;
            [Column(TypeName = "datetime2")]

            public DateTime FechaActualizacion { get; set; }
            [Display(Name = "Es Posible Eliminar")]

        public bool isDelete { get; set; }
        }


}
