namespace PatientRegistrationApp.Models
{
    // Part 2: Patient class with appropriate C# data types
    public class Patient
    {
        // Explicit data type declarations
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Department { get; set; } = string.Empty;
        public double ConsultationFee { get; set; }
        public bool IsAdmitted { get; set; }
        public string Priority { get; set; } = string.Empty; // Critical, High, Medium, Low, Routine

        public override string ToString()
        {
            string status = IsAdmitted ? "Admitted" : "Discharged";
            return $"ID: {PatientId,-10} | Name: {PatientName,-20} | Age: {Age,-4} | " +
                   $"Dept: {Department,-15} | Fee: {ConsultationFee,8:F2} | " +
                   $"Status: {status,-12} | Priority: {Priority}";
        }
    }
}
