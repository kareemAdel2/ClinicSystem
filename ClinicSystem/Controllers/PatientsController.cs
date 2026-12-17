using ClinicSystem.Data;
using ClinicSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem.Controllers
{
    public class PatientsController : Controller
    {
        private readonly ClinicDbContext _context;
        public PatientsController(ClinicDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var patient = await _context.Patients.ToListAsync();
            return View(patient);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Patient patient)
        {
            if (ModelState.IsValid) 
            {
                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(patient);

        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if(id  == null)
            {
                return NotFound();
            }
            
            
                var patient = await _context.Patients.FindAsync(id);
                if(patient == null)
                {
                    return NotFound();
                }
            
            return View(patient);   
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,Patient patient)
        {
            if(id != patient.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid) 
            {
                _context.Patients.Update(patient);
                await _context.SaveChangesAsync();
               return RedirectToAction(nameof(Index));
            }
            return View(patient);

        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if(id ==null) return NotFound();
            var patient = await _context.Patients.FindAsync(id);
            if(patient == null) return NotFound();
            return View(patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if(patient != null)
            {
                _context.Patients.Remove(patient);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
        
    }
}
