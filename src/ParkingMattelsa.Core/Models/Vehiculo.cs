using Abp.Domain.Entities.Auditing;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingMattelsa.Models
{
    [Table("vehiculo")]
    public class Vehiculo : FullAuditedEntity
    {
        [Column("placa")]
        [Display(Name = "Placa Vehículo")]
        [Required]
        [Key]
        public string Placa { get; set; }

        [Column("tipo")]
        [Display(Name = "Tipo Vehículo")]
        [Required]
        [ForeignKey("tipo_vehiculo")]
        public int TipoId { get; set; }

        [Column("propietario")]
        [Display(Name = "Propietario Vehículo")]
        [Required]
        [ForeignKey("empleado")]
        public int PropietarioId { get; set; }

        [Column("cilindraje")]
        [Display(Name = "Cilindarje Vehículo (MOTO)")]
        public int Cilindraje { get; set; }

        [Column("tiempos")]
        [Display(Name = "Tiempos Vehículo (MOTO)")]
        public int Tiempos { get; set; }

        [Column("modelo")]
        [Display(Name = "Modelo Vehículo (CARRO)")]
        public int Modelo { get; set; }

        [Column("num_puertas")]
        [Display(Name = "Número de Puertas Vehículo (CARRO)")]
        public int NumPuertas { get; set; }

        [Column("photo")]
        public string Photo { get; set; }

        [Required]
        public virtual Empleado Empleado { get; set; }

        [Required]
        public virtual TipoVehiculo TipoVehiculo { get; set; }
    }
}
