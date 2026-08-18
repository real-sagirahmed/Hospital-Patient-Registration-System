namespace PatientRegistrationApp.Exceptions
{
    // Part 8: Custom exception for invalid consultation fee
    public class InvalidFeeException : Exception
    {
        public double InvalidFee { get; }

        public InvalidFeeException(double fee)
            : base($"Consultation fee {fee:F2} is invalid. Fee must be greater than 0.")
        {
            InvalidFee = fee;
        }

        public InvalidFeeException(string message) : base(message)
        {
            InvalidFee = 0;
        }
    }
}
