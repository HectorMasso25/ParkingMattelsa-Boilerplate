using ParkingMattelsa.TipoVehiculos.DTO;

namespace ParkingMattelsa.Vehiculos.DTO
{
    public class CreateVehiculoInput
    {
        public string Placa { get; set; }


        public int TipoId { get; set; }


        public int PropietarioId { get; set; }


        public int Cilindraje { get; set; }


        public int Tiempos { get; set; }


        public int Modelo { get; set; }


        public int NumPuertas { get; set; }


        public string Photo { get; set; }
        
    }
}
