using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RentalcarManagementSystem.Models;
using RentalcarManagementSystem.Services;

namespace RentalcarManagementSystem.Controllers
{
    [Authorize(Roles = "admin")]
    [Route("/admin/[controller]/{action=Index}/{id?}")]
    public class CarsController : Controller
    {
        private readonly ApplicationDbContext context;
        private readonly IWebHostEnvironment environment;

        public CarsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            this.context = context;
            this.environment = environment;
        }

        // ========================= INDEX =========================
        public async Task<IActionResult> Index(string? status, string? sortOrder)
        {
            var cars = context.Cars.AsQueryable();

            // FILTER BY STATUS (Available / Rented / Maintenance)
            if (!string.IsNullOrEmpty(status) &&
                Enum.TryParse<CarSign>(status, out var parsedStatus))
            {
                cars = cars.Where(c => c.Status == parsedStatus);
            }

            // SORTING
            cars = sortOrder switch
            {
                "name_desc" => cars.OrderByDescending(c => c.Name),
                "Brand" => cars.OrderBy(c => c.Brand),
                "brand_desc" => cars.OrderByDescending(c => c.Brand),
                "Price" => cars.OrderBy(c => c.Price),
                "price_desc" => cars.OrderByDescending(c => c.Price),
                _ => cars.OrderBy(c => c.Name),
            };

            return View(await cars.ToListAsync());
        }

        // ========================= CREATE =========================
        [HttpGet]
        public IActionResult Create()
        {
            ViewData["Statuses"] = GetStatusList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CarDbto carDbto)
        {
            if (carDbto.ImageFile == null)
            {
                ModelState.AddModelError("ImageFile", "Image is required");
            }

            if (!ModelState.IsValid)
            {
                ViewData["Statuses"] = GetStatusList();
                return View(carDbto);
            }

            string newFileName =
                DateTime.Now.ToString("yyyyMMddHHmmssfff") +
                Path.GetExtension(carDbto.ImageFile!.FileName);

            string imagePath = Path.Combine(environment.WebRootPath, "Car", newFileName);

            using (var stream = System.IO.File.Create(imagePath))
            {
                carDbto.ImageFile.CopyTo(stream);
            }

            var car = new Car
            {
                Name = carDbto.Name,
                Brand = carDbto.Brand,
                Category = carDbto.Category,
                Price = carDbto.Price,
                Description = carDbto.Description,
                ImageFileName = newFileName,
                CreatedAt = DateTime.Now,
                Status = carDbto.Status
            };

            context.Cars.Add(car);
            context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // ========================= EDIT =========================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var car = context.Cars.Find(id);
            if (car == null) return RedirectToAction(nameof(Index));

            var carDbto = new CarDbto
            {
                Id = car.Id,
                Name = car.Name,
                Brand = car.Brand,
                Category = car.Category,
                Price = car.Price,
                Description = car.Description,
                Status = car.Status,
                CreatedAt = car.CreatedAt
            };

            ViewData["ImageFileName"] = car.ImageFileName;
            ViewData["Statuses"] = GetStatusList();

            return View(carDbto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, CarDbto carDbto)
        {
            var car = context.Cars.Find(id);
            if (car == null) return RedirectToAction(nameof(Index));

            if (!ModelState.IsValid)
            {
                ViewData["ImageFileName"] = car.ImageFileName;
                ViewData["Statuses"] = GetStatusList();
                return View(carDbto);
            }

            if (carDbto.ImageFile != null)
            {
                string newFileName =
                    DateTime.Now.ToString("yyyyMMddHHmmssfff") +
                    Path.GetExtension(carDbto.ImageFile.FileName);

                string imagePath = Path.Combine(environment.WebRootPath, "Car", newFileName);

                using (var stream = System.IO.File.Create(imagePath))
                {
                    carDbto.ImageFile.CopyTo(stream);
                }

                string oldPath = Path.Combine(environment.WebRootPath, "Car", car.ImageFileName);
                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);

                car.ImageFileName = newFileName;
            }

            car.Name = carDbto.Name;
            car.Brand = carDbto.Brand;
            car.Category = carDbto.Category;
            car.Price = carDbto.Price;
            car.Description = carDbto.Description;
            car.Status = carDbto.Status;

            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // ========================= DELETE =========================
        public IActionResult Delete(int id)
        {
            var car = context.Cars.Find(id);
            if (car == null) return RedirectToAction(nameof(Index));

            string imagePath = Path.Combine(environment.WebRootPath, "Car", car.ImageFileName);
            if (System.IO.File.Exists(imagePath))
                System.IO.File.Delete(imagePath);

            context.Cars.Remove(car);
            context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // ========================= STATUS =========================
        [HttpPost]
        public IActionResult MarkAsRented(int id)
        {
            var car = context.Cars.Find(id);
            if (car == null) return NotFound();

            car.Status = CarSign.Rented;
            context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult MarkAsAvailable(int id)
        {
            var car = context.Cars.Find(id);
            if (car == null) return NotFound();

            car.Status = CarSign.Available; // ✅ FIXED
            context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // ========================= HELPERS =========================
        private List<SelectListItem> GetStatusList()
        {
            return Enum.GetValues(typeof(CarSign))
                .Cast<CarSign>()
                .Select(s => new SelectListItem
                {
                    Value = s.ToString(),
                    Text = s.ToString()
                })
                .ToList();
        }
    }
}
