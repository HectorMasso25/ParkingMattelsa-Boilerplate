using Abp.Domain.Entities.Auditing;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingMattelsa.Models
{
    [Table("celda")]
    public class Celda : FullAuditedEntity
    {
        [Column("id")]
        [Display(Name = "Número de Celda")]
        [Required]
        [Key]
        public int Id { get; set; }

        [Column("estado")]
        [Display(Name = "Estado de la Celda")]
        [Required]
        public string Estado { get; set; }
    }
}
