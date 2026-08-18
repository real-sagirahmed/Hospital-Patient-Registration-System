namespace PatientRegistrationAPI.Models
{
    public class Department
    {
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; } = string.Empty;

        // Navigation Property
        public ICollection<Patient>? Patients { get; set; }
    }
}
