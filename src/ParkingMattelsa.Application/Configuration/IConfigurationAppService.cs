using System.Threading.Tasks;
using ParkingMattelsa.Configuration.Dto;

namespace ParkingMattelsa.Configuration
{
    public interface IConfigurationAppService
    {
        Task ChangeUiTheme(ChangeUiThemeInput input);
    }
}
