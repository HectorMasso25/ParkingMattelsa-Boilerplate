using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingMattelsa.Reportes.DTO
{
    public class GetReporteInput
    {
        public DateTime DateTime { get; set; }
        public string Nombre { get; set; }
        public string Placa { get; set; }
    }
}
