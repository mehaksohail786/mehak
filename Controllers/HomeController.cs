using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication8.Models;
using static WebApplication8.Models.Appdbcontext;

namespace WebApplication8.Controllers
{
    public class HomeController : Controller
    {
        private readonly Appdbcontext _context;
     
        public HomeController(Appdbcontext context)  
        {
            this._context = context;
        }

        public IActionResult Index()
        {
            viewmodel dhVhVM = new viewmodel()
            {
                employees = _context.Employees.ToList(),
                department = _context.departments.ToList()
            };

            return View(dhVhVM);
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult Index(DashboardVM model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _context.departments.Add(model.Department);
        //        _context.SaveChanges();

        //        return RedirectToAction(Index);
        //    }

            // Reload lists if validation fails
        //    model.Employees = _context.Employees.ToList();
        //    model.Departments = _context.departments.ToList();

        //    return View(model);
        //}



        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult emp()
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
