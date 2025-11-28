using GymManagementBLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IAnalyticsService _analyticsService;

        #region Ways Of Binding
        /* BY ORDER
         * Form binding <input name ="id"/> 
         * Route Binding
         * Query String  -> member/details?id=1
         * Model Binding -> can binf to the model from the form (automatically)
         * 
         */
        #endregion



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

        #region ViewBag, TempData, ViewData
        /* Transfer from :
         * 1 - Controller to View, 2 - View to Partial View, 3 - From View To Layout
         * 4 - From Action To Action
         * 
         * [From Controller to View or Partail or Layout (in The Same request [One]) in Ram] Those:
         * 1 - ViewBag :  Didn't need Cast (Dynamic)-> ViewBag.MyProb = Value 
         * 2 - ViewData : Need explicit cast(Dictionary <string, object>) -> ViewData["Key"] = Value
         * 
         * TempData :
         * [Pass Data From Request to next Request only (alive 2 requests)] usually after redirect
         * Storred in session, explicit cast is needing if you don't want to deal with object
         *   
         */
        #endregion

        public HomeController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }
        public ActionResult Index()
        {
            var data = _analyticsService.GetAnalyticsData();
            return View(data);
        }
        //[NonAction]
        public FileResult DownloadFile()
        {
            var FilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "css", "site.css");
            var FileBytes = System.IO.File.ReadAllText(FilePath);
            return File(FileBytes, "text/css", "DownloadableFile.css"); // it accept byteArray not string
        }
    }
}
