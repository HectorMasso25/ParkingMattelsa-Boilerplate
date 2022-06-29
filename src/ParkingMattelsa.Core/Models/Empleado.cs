using Abp.Domain.Entities.Auditing;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingMattelsa.Models
{
    [Table("empleado")]
    public class Empleado: FullAuditedEntity
    {

        [Column("cc")]
        [Display(Name = "Cédula")]
        [Required]
        [Key]
        public int Cc { get; set; }

        [Column("nombre")]
        [Display(Name = "Nombre")]
        public string NombreEmpleado { get; set; }
    }
}
