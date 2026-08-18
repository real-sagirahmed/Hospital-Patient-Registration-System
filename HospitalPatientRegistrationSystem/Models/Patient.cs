namespace HospitalPatientRegistrationSystem.Models
{
    public class Patient
    {
        public int PatientID { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int DepartmentID { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        // Aggregate Fields (Calculated based on Registrations)
        public decimal? TotalFee { get; set; }
        public decimal? AverageFee { get; set; }
        public string? Priority { get; set; }
        public bool? IsAdmitted { get; set; }

        // Navigation Properties
        public Department? Department { get; set; }
        public List<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
