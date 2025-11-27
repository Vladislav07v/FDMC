using FDMC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace FDMC.Controllers
{
    public class CatController : Controller
    {
        private readonly ILogger<CatController> _logger;
        private readonly FDMCDbContext _context;

        public CatController(ILogger<CatController> logger, FDMCDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index(int? typeId)
        {
            var allCats = _context.Cats.ToList();
            return View(allCats);
        }

        public IActionResult CreateCat(int? id)
        {
            if (id == null)
            {
                return View(new Cat());
            }

            var cat = _context.Cats.SingleOrDefault(x => x.Id == id);
            if (cat == null) return NotFound();
            return View(cat);
        }

        public IActionResult DisplayCat(int? id)
        {
            if (id == null)
            {
                return View(new Cat());
            }

            var cat = _context.Cats.SingleOrDefault(x => x.Id == id);
            if (cat == null) return NotFound();
            return View(cat);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateEditCatForm(Cat model)
        {
            if (!ModelState.IsValid)
            {
                return View("CreateCat", model);
            }
            if (model.Id == 0)
            {
                _context.Cats.Add(model);
            }
            else
            {
                var existing = _context.Cats.SingleOrDefault(x => x.Id == model.Id);
                if (existing == null) return NotFound();

                existing.Name = model.Name;
                existing.Age = model.Age;
                existing.Breed = model.Breed;
                existing.ImageUrl = model.ImageUrl;
            }

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DisplayCatForm(Cat model)
        {
            if (!ModelState.IsValid)
            {
                return View("DisplayCat", model);
            }
            if (model.Id == 0)
            {
                _context.Cats.Add(model);
            }
            else
            {
                var existing = _context.Cats.SingleOrDefault(x => x.Id == model.Id);
                if (existing == null) return NotFound();

                existing.Name = model.Name;
                existing.Age = model.Age;
                existing.Breed = model.Breed;
                existing.ImageUrl = model.ImageUrl;
            }

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult DeleteCat(int id)
        {
            var cat = _context.Cats.SingleOrDefault(x => x.Id == id);
            if (cat == null) return NotFound();
            _context.Cats.Remove(cat);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
