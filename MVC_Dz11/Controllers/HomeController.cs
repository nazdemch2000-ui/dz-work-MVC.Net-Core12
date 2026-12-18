using Microsoft.AspNetCore.Mvc;
using MVC_Dz11.Intefaces;
using MVC_Dz11.Models;
using System.Diagnostics;

namespace MVC_Dz11.Controllers
{
    public class HomeController : Controller
    {
        private readonly INotes _notes;

        public HomeController(INotes notes)
        {
            _notes = notes;
        }
        public IActionResult Index()
        {
            var notes = _notes.GetAllNotes();
            return View(notes);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
