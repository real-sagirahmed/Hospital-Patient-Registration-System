using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalPatientRegistrationSystem.Data;
using HospitalPatientRegistrationSystem.Models;
using HospitalPatientRegistrationSystem.ViewModels;

namespace HospitalPatientRegistrationSystem.Controllers
{
    public class PatientsController : Controller
    {
        private readonly AppDbContext _context;

        public PatientsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Patients (Search & Filter Feature)
        public async Task<IActionResult> Index(string searchAction, string searchKeyword)
        {
            var patients = _context.Patients.Include(p => p.Department).AsQueryable();

            if (!string.IsNullOrEmpty(searchAction))
            {
                switch (searchAction)
                {
                    case "SearchByID":
                        if (int.TryParse(searchKeyword, out int id))
                            patients = patients.Where(p => p.PatientID == id);
                        break;
                    case "SearchByName":
                        if (!string.IsNullOrEmpty(searchKeyword))
                            patients = patients.Where(p => p.PatientName.Contains(searchKeyword));
                        break;
                    case "AdmittedPatients":
                        patients = patients.Where(p => p.IsAdmitted == true);
                        break;
                    case "CriticalPriority":
                        patients = patients.Where(p => p.Priority == "Critical");
                        break;
                    case "HighestFee":
                        patients = patients.OrderByDescending(p => p.TotalFee).Take(1);
                        break;
                    case "SortByTotalFee":
                        patients = patients.OrderByDescending(p => p.TotalFee);
                        break;
                }
            }

            ViewBag.SearchAction = searchAction;
            ViewBag.SearchKeyword = searchKeyword;

            return View(await patients.ToListAsync());
        }

        // GET: Patients/Create
        public IActionResult Create()
        {
            var vm = new PatientVM
            {
                DepartmentList = _context.Departments.ToList()
            };
            return View(vm);
        }

        // POST: Patients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PatientVM vm)
        {
            if (ModelState.IsValid)
            {
                var patient = new Patient
                {
                    PatientName = vm.PatientName,
                    DepartmentID = vm.DepartmentID,
                    RegistrationDate = vm.RegistrationDate
                };
                _context.Add(patient);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            vm.DepartmentList = _context.Departments.ToList();
            return View(vm);
        }

        // GET: Patients/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();

            var vm = new PatientVM
            {
                PatientID = patient.PatientID,
                PatientName = patient.PatientName,
                DepartmentID = patient.DepartmentID,
                RegistrationDate = patient.RegistrationDate,
                DepartmentList = _context.Departments.ToList()
            };
            return View(vm);
        }

        // POST: Patients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PatientVM vm)
        {
            if (id != vm.PatientID) return NotFound();
            if (ModelState.IsValid)
            {
                var patient = await _context.Patients.FindAsync(id);
                if (patient == null) return NotFound();
                
                patient.PatientName = vm.PatientName;
                patient.DepartmentID = vm.DepartmentID;
                patient.RegistrationDate = vm.RegistrationDate;
                
                _context.Update(patient);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            vm.DepartmentList = _context.Departments.ToList();
            return View(vm);
        }

        // GET: Patients/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var patient = await _context.Patients
                .Include(p => p.Department)
                .FirstOrDefaultAsync(m => m.PatientID == id);
            if (patient == null) return NotFound();
            return View(patient);
        }

        // POST: Patients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient != null)
            {
                _context.Patients.Remove(patient);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
