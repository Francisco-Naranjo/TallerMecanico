using Microsoft.EntityFrameworkCore;
using TallerMecanico.Models.Entidades;

namespace TallerMecanico.Data
{
    public class DatosDbContext : DbContext
    {
        public DatosDbContext(DbContextOptions op):base(op) 
        { 
        }

        // Tablas
        public DbSet<ClienteModel> Clientes { get; set; }
        public DbSet<MecanicoModel> Mecanicos { get; set; }
        public DbSet<VehiculoModel> Vehiculos { get; set; }
        public DbSet<ServicioModel> Servicios { get; set; }
        public DbSet<OrdenTrabajoModel> OrdenesTrabajo { get; set; }

    }
}
