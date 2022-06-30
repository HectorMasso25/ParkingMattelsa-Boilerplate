using System;

namespace ParkingMattelsa.Registros.DTO
{
    public class GetRegistroOutput
    {
        public int Id { get; set; }

        public int CcIngreso { get; set; }

        public string VehiculoIngreso { get; set; }

        public DateTime FechaIngreso { get; set; }

        public DateTime HoraIngreso { get; set; }

        public Nullable<DateTime> FechaSalida { get; set; }

        public Nullable<DateTime> HoraSalida { get; set; }

        public int Celda { get; set; }
    }
}
