using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingMattelsa.Registros.DTO
{
    public class UpdateRegistroInput
    {
        public int Id { get; set; }

        public int CcIngreso { get; set; }

        public string VehiculoIngreso { get; set; }

        public DateTime FechaIngreso { get; set; }

        public TimeSpan HoraIngreso { get; set; }

        public DateTime FechaSalida { get; set; }

        public TimeSpan HoraSalida { get; set; } = TimeSpan.MinValue;

        public int Celda { get; set; }
    }
}
