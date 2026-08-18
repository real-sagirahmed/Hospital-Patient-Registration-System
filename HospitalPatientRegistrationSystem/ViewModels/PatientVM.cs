using System.ComponentModel.DataAnnotations;
using HospitalPatientRegistrationSystem.Models;

namespace HospitalPatientRegistrationSystem.ViewModels
{
    public class PatientVM
    {
        public int PatientID { get; set; }

        [Required(ErrorMessage = "Patient Name is required.")]
        [Display(Name = "Patient Name")]
        public string PatientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a department.")]
        [Display(Name = "Department")]
        public int DepartmentID { get; set; }

        [Display(Name = "Registration Date")]
        [DataType(DataType.Date)]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        // Dropdown List for Departments
        public List<Department>? DepartmentList { get; set; }
    }
}
