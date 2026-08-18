namespace PatientRegistrationApp.Exceptions
{
    // Part 8: Custom exception for invalid user input
    public class InvalidInputException : Exception
    {
        public string FieldName { get; }

        public InvalidInputException(string fieldName, string message)
            : base(message)
        {
            FieldName = fieldName;
        }
    }
}
