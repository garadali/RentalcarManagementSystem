using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentalcarManagementSystem.Models;
using RentalcarManagementSystem.Services;
using System.Diagnostics;

namespace RentalcarManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext context;

        public HomeController(ApplicationDbContext context)
        {
            this.context = context;
        }

        // GET: Home/Index
        public IActionResult Index()
        {
            // Get the 4 newest cars
            var cars = context.Cars
                              .OrderByDescending(p => p.Id)
                              .Take(8)
                              .ToList();

            return View(cars); // Pass them to the view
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

        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var car = context.Cars.FirstOrDefault(c => c.Id == id);
            if (car == null)
            {
                return NotFound();
            }

            return View(car);
        }


    }
}
