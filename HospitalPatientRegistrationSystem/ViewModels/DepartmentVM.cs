using System.ComponentModel.DataAnnotations;

namespace HospitalPatientRegistrationSystem.ViewModels
{
    public class DepartmentVM
    {
        public int DepartmentID { get; set; }

        [Required(ErrorMessage = "Department Name is required.")]
        [Display(Name = "Department Name")]
        public string DepartmentName { get; set; } = string.Empty;
    }
}
