using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebHost.HostDb;

namespace WebHost
{
    public class HomeController : Controller
    {
        private readonly IConfigService _srv;

        public HomeController(IConfigService srv)
        {
            _srv = srv;
        }


        public async Task<IActionResult> Index()
        {
            var list = await _srv.ConfigModels.ToListAsync();
            return Json(list);
        }

    }
}
