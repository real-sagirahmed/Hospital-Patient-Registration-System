using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalPatientRegistrationSystem.Data;
using HospitalPatientRegistrationSystem.Models;
using HospitalPatientRegistrationSystem.ViewModels;

namespace HospitalPatientRegistrationSystem.Controllers
{
    public class RegistrationsController : Controller
    {
        private readonly AppDbContext _context;

        public RegistrationsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Registrations
        public async Task<IActionResult> Index()
        {
            var registrations = _context.Registrations.Include(r => r.Patient);
            return View(await registrations.ToListAsync());
        }

        // GET: Registrations/Create
        public IActionResult Create()
        {
            var vm = new RegistrationVM
            {
                PatientList = _context.Patients.ToList()
            };
            return View(vm);
        }

        // POST: Registrations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegistrationVM vm)
        {
            if (ModelState.IsValid)
            {
                var registration = new Registration
                {
                    PatientID = vm.PatientID,
                    ServiceName = vm.ServiceName,
                    ConsultationFee = vm.ConsultationFee
                };
                _context.Add(registration);
                await _context.SaveChangesAsync();

                await CalculatePatientAggregates(registration.PatientID); // Update Aggregates

                return RedirectToAction(nameof(Index));
            }
            vm.PatientList = _context.Patients.ToList();
            return View(vm);
        }

        // GET: Registrations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var registration = await _context.Registrations.FindAsync(id);
            if (registration == null) return NotFound();

            var vm = new RegistrationVM
            {
                RegistrationID = registration.RegistrationID,
                PatientID = registration.PatientID,
                ServiceName = registration.ServiceName,
                ConsultationFee = registration.ConsultationFee,
                PatientList = _context.Patients.ToList()
            };
            return View(vm);
        }

        // POST: Registrations/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RegistrationVM vm)
        {
            if (id != vm.RegistrationID) return NotFound();
            if (ModelState.IsValid)
            {
                var registration = await _context.Registrations.FindAsync(id);
                if (registration == null) return NotFound();
                
                registration.PatientID = vm.PatientID;
                registration.ServiceName = vm.ServiceName;
                registration.ConsultationFee = vm.ConsultationFee;
                
                _context.Update(registration);
                await _context.SaveChangesAsync();

                await CalculatePatientAggregates(registration.PatientID); // Update Aggregates

                return RedirectToAction(nameof(Index));
            }
            vm.PatientList = _context.Patients.ToList();
            return View(vm);
        }

        // GET: Registrations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var registration = await _context.Registrations
                .Include(r => r.Patient)
                .FirstOrDefaultAsync(m => m.RegistrationID == id);
            if (registration == null) return NotFound();
            return View(registration);
        }

        // POST: Registrations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var registration = await _context.Registrations.FindAsync(id);
            if (registration != null)
            {
                int patientId = registration.PatientID; 
                _context.Registrations.Remove(registration);
                await _context.SaveChangesAsync();

                await CalculatePatientAggregates(patientId); // Update Aggregates
            }
            return RedirectToAction(nameof(Index));
        }

        // Private Helper: Update aggregate fields in Patient
        private async Task CalculatePatientAggregates(int patientId)
        {
            var patient = await _context.Patients.FindAsync(patientId);
            if (patient == null) return;

            var registrations = await _context.Registrations.Where(r => r.PatientID == patientId).ToListAsync();

            if (registrations.Any())
            {
                patient.TotalFee = registrations.Sum(r => r.ConsultationFee);
                patient.AverageFee = registrations.Average(r => r.ConsultationFee);

                // Priority Logic based on Average Fee (Custom rule)
                if (patient.AverageFee >= 5000) patient.Priority = "Critical";
                else if (patient.AverageFee >= 3000) patient.Priority = "High";
                else if (patient.AverageFee >= 1500) patient.Priority = "Medium";
                else if (patient.AverageFee >= 500) patient.Priority = "Low";
                else patient.Priority = "Routine";

                // Admitted Logic (Admitted if Critical or High)
                patient.IsAdmitted = (patient.Priority == "Critical" || patient.Priority == "High");
            }
            else
            {
                patient.TotalFee = null;
                patient.AverageFee = null;
                patient.Priority = null;
                patient.IsAdmitted = null;
            }

            _context.Update(patient);
            await _context.SaveChangesAsync();
        }
    }
}
