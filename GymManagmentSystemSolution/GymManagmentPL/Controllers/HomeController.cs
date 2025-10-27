using GymManagementBLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAnalyticsService _analyticsService;

        //[NonAction]

        #region Return Types
        /*
        ViewResult -> view page;
        EmptyResult -> Nothing;
        RedirectResult -> Another action or Url
        JsonResult -> Data in Json Format -- often in API or AJAX
        ContentResult -> Text or Html content
        FileResult -> Return A downloadable File
        */
        #endregion

        public HomeController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }
        public IActionResult Index()
        {
            var data = _analyticsService.GetAnalyticsData();
            return View(data);
        }

        public FileResult DownloadFile()
        {
            var FilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "css", "site.css");
            var FileBytes = System.IO.File.ReadAllText(FilePath);
            return File(FileBytes, "text/css", "DownloadableFile.css"); // it accept byteArray not string
        }
    }
}
