using System.ComponentModel.DataAnnotations;
using HospitalPatientRegistrationSystem.Models;

namespace HospitalPatientRegistrationSystem.ViewModels
{
    public class RegistrationVM
    {
        public int RegistrationID { get; set; }

        [Required(ErrorMessage = "Please select a patient.")]
        [Display(Name = "Patient")]
        public int PatientID { get; set; }

        [Required(ErrorMessage = "Service Name is required.")]
        [Display(Name = "Service Name")]
        public string ServiceName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Consultation Fee is required.")]
        [Range(0, 100000, ErrorMessage = "Fee must be a positive number.")]
        public decimal ConsultationFee { get; set; }

        // Dropdown List for Patients
        public List<Patient>? PatientList { get; set; }
    }
}
