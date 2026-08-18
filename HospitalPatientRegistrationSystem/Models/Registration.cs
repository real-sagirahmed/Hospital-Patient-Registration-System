namespace HospitalPatientRegistrationSystem.Models
{
    public class Registration
    {
        public int RegistrationID { get; set; }
        public int PatientID { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public decimal ConsultationFee { get; set; }

        // Navigation Property
        public Patient? Patient { get; set; }
    }
}
