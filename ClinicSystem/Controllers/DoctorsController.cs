using ClinicSystem.Data;
using ClinicSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly ClinicDbContext _context;
        public DoctorsController(ClinicDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var doctorList = await _context.Doctors.ToListAsync();
            return View(doctorList);
        }

        [HttpGet]
        public IActionResult Create()
        {
                   return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                _context.Doctors.Add(doctor);
                await _context.SaveChangesAsync();
               return RedirectToAction(nameof(Index));
            }
            return View(doctor);
           
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if(id  == null)
            {
                return NotFound();
            }
            var doctor = await _context.Doctors.FindAsync(id);
            if(doctor == null)
            {
                return NotFound();
            }
            return View(doctor);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,Doctor doctor)
        {
           if(id != doctor.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                _context.Doctors.Update(doctor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(doctor);

        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }
            return View(doctor);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor != null)
            {
                _context.Doctors.Remove(doctor);
                await _context.SaveChangesAsync();
           
            }
            return RedirectToAction(nameof(Index));

        }
    }
}
