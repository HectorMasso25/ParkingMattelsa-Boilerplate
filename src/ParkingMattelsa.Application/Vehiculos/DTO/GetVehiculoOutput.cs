using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingMattelsa.Vehiculos.DTO
{
    public class GetVehiculoOutput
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
