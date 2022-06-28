using Microsoft.AspNetCore.Mvc;
using Abp.AspNetCore.Mvc.Authorization;
using ParkingMattelsa.Controllers;

namespace ParkingMattelsa.Web.Controllers
{
    [AbpMvcAuthorize]
    public class HomeController : ParkingMattelsaControllerBase
    {
        public ActionResult Index()
        {
            return View();
        }
    }
}
