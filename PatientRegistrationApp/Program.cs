using PatientRegistrationApp.Exceptions;
using PatientRegistrationApp.Models;
using PatientRegistrationApp.Services;

// Part 1: Welcome Message
Console.WriteLine("========================================");
Console.WriteLine("  Hospital Patient Registration System  ");
Console.WriteLine("========================================");
Console.WriteLine();

PatientService patientService = new PatientService();
string choice = "";

// Part 4: Main loop - do-while
do
{
    Console.WriteLine("\n--- MAIN MENU ---");
    Console.WriteLine("1. Register Patients       (Parts 2, 3, 4)");
    Console.WriteLine("2. Array Fee Statistics    (Part 5)");
    Console.WriteLine("3. Collection Operations   (Part 6)");
    Console.WriteLine("4. Search and Sort         (Part 7)");
    Console.WriteLine("5. LINQ Queries            (Part 9)");
    Console.WriteLine("6. Display All Patients");
    Console.WriteLine("0. Exit");
    Console.Write("Choice: ");

    choice = Console.ReadLine()?.Trim() ?? "0";

    switch (choice)
    {
        case "1": RegisterPatients(patientService);              break;
        case "2": patientService.ShowArrayStatistics();          break;
        case "3": patientService.DemonstrateCollections();       break;
        case "4": SearchAndSort(patientService);                 break;
        case "5": patientService.RunLinqQueries();               break;
        case "6": patientService.DisplayAllPatients();           break;
        case "0": Console.WriteLine("\nGoodbye!"); break;
        default:  Console.WriteLine("Invalid choice."); break;
    }

    if (choice != "0")
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
        try { Console.Clear(); } catch { }
    }

} while (choice != "0");


// ============================================================
// Part 2, 3, 4: Register a Patient
// ============================================================
static void RegisterPatients(PatientService service)
{
    Console.WriteLine("\n--- PATIENT REGISTRATION ---");

    try
    {
        // Part 2 & 3: Input and validation
        Patient patient = GetPatientInput();
        service.AddPatient(patient);

        Console.WriteLine("\nRegistered successfully.");

        // Part 2: Display entered info
        Console.WriteLine("\nEntered Info:");
        service.DisplayPatient(patient);
    }
    catch (InvalidFeeException ex)
    {
        // Part 8: Custom exception
        Console.WriteLine($"[InvalidFeeException] {ex.Message}");
        Console.WriteLine($"Invalid value: {ex.InvalidFee}");
    }
    catch (InvalidInputException ex)
    {
        // Part 8: Custom exception
        Console.WriteLine($"[InvalidInputException] {ex.FieldName}: {ex.Message}");
    }
    catch (Exception ex)
    {
        // Part 8: General exception
        Console.WriteLine($"[Exception] {ex.Message}");
    }

    // Part 4: Demonstrate for loop
    DemonstrateForLoop(service);
}


// ============================================================
// Part 2: Get Patient Input - Variables & Data Types
// Part 3: Program Flow - fee validation, status, priority
// ============================================================
static Patient GetPatientInput()
{
    // Part 2: Explicit data types
    string patientId;
    string patientName;
    int    age;
    string department;
    double consultationFee;
    bool   isAdmitted;
    string priority;

    Console.Write("Patient ID      : ");
    patientId = Console.ReadLine()?.Trim() ?? "";
    if (string.IsNullOrWhiteSpace(patientId))
        throw new InvalidInputException("PatientId", "Cannot be empty.");

    Console.Write("Patient Name    : ");
    patientName = Console.ReadLine()?.Trim() ?? "";
    if (string.IsNullOrWhiteSpace(patientName))
        throw new InvalidInputException("PatientName", "Cannot be empty.");

    // Part 2: var (implicit type)
    Console.Write("Age             : ");
    var ageInput = Console.ReadLine();
    if (!int.TryParse(ageInput, out age) || age <= 0 || age > 150)
        throw new InvalidInputException("Age", $"'{ageInput}' is invalid. Must be 1-150.");

    Console.WriteLine("Departments     : Cardiology | Neurology | Orthopedics | Pediatrics | General | Emergency");
    Console.Write("Department/Ward : ");
    department = Console.ReadLine()?.Trim() ?? "";
    if (string.IsNullOrWhiteSpace(department))
        throw new InvalidInputException("Department", "Cannot be empty.");

    // Part 3: Check if fee is valid
    Console.Write("Consultation Fee: ");
    var feeInput = Console.ReadLine();
    if (!double.TryParse(feeInput, out consultationFee))
        throw new InvalidInputException("ConsultationFee", $"'{feeInput}' is not a valid number.");
    if (consultationFee <= 0)
        throw new InvalidFeeException(consultationFee); // Part 8: throw custom exception

    // Part 3: Admitted / Discharged
    Console.Write("Admitted? (yes/no): ");
    var admittedInput = Console.ReadLine()?.Trim().ToLower();
    isAdmitted = (admittedInput == "yes" || admittedInput == "y");

    // Part 3: Priority level
    Console.WriteLine("Priority: 1-Critical | 2-High | 3-Medium | 4-Low | 5-Routine");
    Console.Write("Priority (1-5)  : ");
    var priorityInput = Console.ReadLine()?.Trim();

    // Part 2: var for dictionary
    var priorityMap = new Dictionary<string, string>
    {
        { "1", "Critical" }, { "2", "High" }, { "3", "Medium" },
        { "4", "Low" },      { "5", "Routine" }
    };

    if (priorityInput == null || !priorityMap.TryGetValue(priorityInput, out string? pv))
        throw new InvalidInputException("Priority", $"'{priorityInput}' invalid. Enter 1-5.");

    priority = pv!;

    // Part 2: var (implicit) for patient object
    var patient = new Patient
    {
        PatientId       = patientId,
        PatientName     = patientName,
        Age             = age,
        Department      = department,
        ConsultationFee = consultationFee,
        IsAdmitted      = isAdmitted,
        Priority        = priority
    };

    return patient;
}


// ============================================================
// Part 4: Loop Demonstration (for loop)
// ============================================================
static void DemonstrateForLoop(PatientService service)
{
    List<Patient> patients = service.GetAllPatients();
    if (patients.Count == 0) return;

    Console.WriteLine("\n--- LOOP DEMONSTRATION (Part 4) ---");

    // for loop
    Console.WriteLine("\n[for loop] Registered Patients:");
    for (int i = 0; i < patients.Count; i++)
    {
        Console.WriteLine($"  [{i + 1}] {patients[i].PatientId} - {patients[i].PatientName}");
    }
}


// ============================================================
// Part 7: Search & Sort Menu
// ============================================================
static void SearchAndSort(PatientService service)
{
    Console.WriteLine("\n--- SEARCH & SORT (Part 7) ---");
    Console.WriteLine("1. Search by Patient ID");
    Console.WriteLine("2. Search by Patient Name");
    Console.WriteLine("3. Sort by Name (Bubble Sort)");
    Console.WriteLine("4. Sort by Consultation Fee");
    Console.WriteLine("0. Back");
    Console.Write("Choice: ");

    string? c = Console.ReadLine()?.Trim();
    switch (c)
    {
        case "1":
            Console.Write("Enter Patient ID: ");
            service.SearchById(Console.ReadLine() ?? "");
            break;
        case "2":
            Console.Write("Enter Name: ");
            service.SearchByName(Console.ReadLine() ?? "");
            break;
        case "3": service.SortByName(); break;
        case "4": service.SortByFee();  break;
    }
}
