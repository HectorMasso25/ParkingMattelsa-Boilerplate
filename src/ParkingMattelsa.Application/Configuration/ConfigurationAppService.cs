using System.Threading.Tasks;
using Abp.Authorization;
using Abp.Runtime.Session;
using ParkingMattelsa.Configuration.Dto;

namespace ParkingMattelsa.Configuration
{
    [AbpAuthorize]
    public class ConfigurationAppService : ParkingMattelsaAppServiceBase, IConfigurationAppService
    {
        public async Task ChangeUiTheme(ChangeUiThemeInput input)
        {
            await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
        }
    }
}
