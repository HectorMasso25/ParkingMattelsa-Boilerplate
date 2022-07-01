using Abp.Domain.Entities.Auditing;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingMattelsa.Models
{
    [Table("registro")]
    public class Registro: FullAuditedEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("cc_ingreso")]
        [Display(Name = "Empleado")]
        [ForeignKey("empleado")]
        public int CcIngreso { get; set; }

        [Column("vehiculo_ingreso")]
        [Display(Name = "Placa Vehiculo")]
        [ForeignKey("vehiculo")]
        public string VehiculoIngreso { get; set; }

        [Column("fecha_ingreso")]
        [Display(Name = "Fecha de Ingreso")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaIngreso { get; set; }

        [Column("hora_ingreso")]
        [Display(Name = "Hora de Ingreso")]
        [DataType(DataType.Time)]
        [DisplayFormat(DataFormatString = "{H:mm:ss}")]
        public DateTime HoraIngreso { get; set; }

        [Column("fecha_salida")]
        [Display(Name = "Fecha de Salida")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]

        public Nullable<DateTime> FechaSalida { get; set; }

        [Column("hora_salida")]
        [Display(Name = "Hora de Salida")]
        [DataType(DataType.Time)]
        [DisplayFormat(DataFormatString = "{H:mm:ss}")]
        public Nullable<DateTime> HoraSalida { get; set; }

        [Column("celda_ingreso")]
        [Display(Name = "Número Parqueadero")]
        [ForeignKey("celda")]
        public int Celda { get; set; }

       
        public virtual Empleado Empleado { get; set; }
        public virtual Celda CeldaInfo { get; set; }
        public virtual Vehiculo Vehiculo { get; set; }
    }
}
