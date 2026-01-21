using EasteryAdminPanel.Areas.AdminPanel.ViewModel;
using EasteryAdminPanel.Data;
using EasteryAdminPanel.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EasteryAdminPanel.Areas.AdminPanel.Controllers
{
    [Authorize(Roles ="AdminPanel")]
    [Area("AdminPanel")]
    public class ChefController : Controller
    {
        private ChefDbContext _context { get; }
        public ChefController(ChefDbContext contex)
        {
            _context = contex;
        }
        public IActionResult Index()
        {
            return View(_context.Chefs.Where(p => !p.IsDeleted));
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            Chef chef = new Chef
            {
                Name = vm.name,
                Specality = vm.specality,
                Description = vm.description,

            };

            if (vm.imageFile != null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(vm.imageFile.FileName);
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);
                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.imageFile.CopyToAsync(stream);
                }

                chef.ImageURL = fileName;
            }


            _context.Chefs.Add(chef);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return BadRequest();

            Chef? chef = _context.Chefs.Where(p => !p.IsDeleted).FirstOrDefault(i => i.Id == id);
            if (chef == null) return NotFound();

            chef.IsDeleted = true;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public IActionResult Update(int? id)
        {
            if (id == null) return BadRequest();
            Chef? chef = _context.Chefs.Where(p => !p.IsDeleted).FirstOrDefault(i => i.Id == id);
            if (chef == null) return NotFound();

            UpdateVM vm = new UpdateVM
            {
                name = chef.Name,
                specality = chef.Specality,
                description = chef.Description,
                id_ = chef.Id,
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdateVM vm)
        {
            if (!ModelState.IsValid) return View(vm);
            Chef? chef = _context.Chefs.Where(p => !p.IsDeleted).FirstOrDefault(i => i.Id == vm.id_);
            if (chef == null) return NotFound();

            chef.Name = vm.name;
            chef.Specality = vm.specality;
            chef.Description = vm.description;
            if(vm.imageFile!=null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(vm.imageFile.FileName);
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);

                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {

                    await vm.imageFile.CopyToAsync(stream);
                }
                chef.ImageURL = fileName;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }
    }
}
