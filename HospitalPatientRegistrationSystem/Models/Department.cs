namespace HospitalPatientRegistrationSystem.Models
{
    public class Department
    {
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; } = string.Empty;

        // Navigation Property
        public List<Patient> Patients { get; set; } = new List<Patient>();
    }
}
