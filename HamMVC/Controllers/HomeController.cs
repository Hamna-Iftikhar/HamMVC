using System.Diagnostics;
using HamMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace HamMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            //ViewData-declare and define
            ViewData["Message"] = "This is Hamna";
            ViewData["DateToday"] = System.DateTime.Now.ToShortDateString();
            
            //array in viewData
             string[] arr = { "Aisha", "Hina", "Bakhz", "Nehu", "Haffa" };
             ViewData["Names"] = arr;

            //TempData-declare and define
            TempData["Info"] = "This is TempData Information";
            return View();
        }

        public IActionResult Privacy()
        {
            //ViewBag-declare and define
            ViewBag.Message = "This is Privacy Page";

            //Model without repository and db
            var students = new List<StudentsModel>()
            {
                new StudentsModel(){ RollNo=101, Name="Hamna", Standard="5th"},
                new StudentsModel(){ RollNo=102, Name="Aisha", Standard="6th"},
                new StudentsModel(){ RollNo=103, Name="Hina", Standard="7th"},
                new StudentsModel(){ RollNo=104, Name="Bakhz", Standard="8th"},
                new StudentsModel(){ RollNo=105, Name="Nehu", Standard="9th"},
            };
            ViewData["StudentsList"] = students;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
