using System.Threading.Tasks;
using ParkingMattelsa.Models.TokenAuth;
using ParkingMattelsa.Web.Controllers;
using Shouldly;
using Xunit;

namespace ParkingMattelsa.Web.Tests.Controllers
{
    public class HomeController_Tests: ParkingMattelsaWebTestBase
    {
        [Fact]
        public async Task Index_Test()
        {
            await AuthenticateAsync(null, new AuthenticateModel
            {
                UserNameOrEmailAddress = "admin",
                Password = "123qwe"
            });

            //Act
            var response = await GetResponseAsStringAsync(
                GetUrl<HomeController>(nameof(HomeController.Index))
            );

            //Assert
            response.ShouldNotBeNullOrEmpty();
        }
    }
}