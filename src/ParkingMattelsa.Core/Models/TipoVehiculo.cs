using Abp.Domain.Entities.Auditing;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingMattelsa.Models
{
    [Table("tipo_vehiculo")]
    public class TipoVehiculo: FullAuditedEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        [Key]
        public int Id { get; set; }

        [Column("nombre")]
        [Display(Name = "Nombre Vehículo")]
        public string Nombre { get; set; }
    }
}
