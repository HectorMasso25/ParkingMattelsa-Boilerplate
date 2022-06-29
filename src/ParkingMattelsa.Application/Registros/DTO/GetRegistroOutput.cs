using System;

namespace ParkingMattelsa.Registros.DTO
{
    public class GetRegistroOutput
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
