using System.Collections;
using PatientRegistrationApp.Models;

namespace PatientRegistrationApp.Services
{
    public class PatientService
    {
        // Part 6: Primary collection - List<Patient>
        private readonly List<Patient> _patients = new List<Patient>();

        // Part 5: Array for consultation fees
        private double[] _feeArray = Array.Empty<double>();

        // ============================================================
        // Core
        // ============================================================

        public void AddPatient(Patient patient)
        {
            _patients.Add(patient);
            RefreshFeeArray();
        }

        private void RefreshFeeArray()
        {
            _feeArray = new double[_patients.Count];
            for (int i = 0; i < _patients.Count; i++)
                _feeArray[i] = _patients[i].ConsultationFee;
        }

        public List<Patient> GetAllPatients() => new List<Patient>(_patients);

        public void DisplayAllPatients()
        {
            if (_patients.Count == 0)
            {
                Console.WriteLine("No patients registered yet.");
                return;
            }

            Console.WriteLine($"\n--- ALL PATIENTS ({_patients.Count}) ---");
            int no = 1;
            foreach (var p in _patients)
                Console.WriteLine($"  {no++}. {p}");
        }

        public void DisplayPatient(Patient p)
        {
            Console.WriteLine($"  Patient ID  : {p.PatientId}");
            Console.WriteLine($"  Name        : {p.PatientName}");
            Console.WriteLine($"  Age         : {p.Age}");
            Console.WriteLine($"  Department  : {p.Department}");
            Console.WriteLine($"  Fee         : {p.ConsultationFee:F2}");
            Console.WriteLine($"  Status      : {(p.IsAdmitted ? "Admitted" : "Discharged")}");
            Console.WriteLine($"  Priority    : {p.Priority}");
        }

        // ============================================================
        // Part 5: Array Operations
        // ============================================================

        public void ShowArrayStatistics()
        {
            Console.WriteLine("\n--- ARRAY FEE STATISTICS (Part 5) ---");

            if (_feeArray.Length == 0)
            {
                Console.WriteLine("No data. Register patients first.");
                return;
            }

            // Traverse with for loop
            Console.WriteLine("\nFee Array (for loop traversal):");
            for (int i = 0; i < _feeArray.Length; i++)
                Console.WriteLine($"  [{i}] {_patients[i].PatientName}: {_feeArray[i]:F2}");

            // Calculate manually
            double highest = _feeArray[0];
            double sum     = 0;

            foreach (double fee in _feeArray)
            {
                if (fee > highest) highest = fee;
                sum += fee;
            }

            Console.WriteLine($"\nTotal Patients : {_feeArray.Length}");
            Console.WriteLine($"Highest Fee    : {highest:F2}");
            Console.WriteLine($"Average Fee    : {sum / _feeArray.Length:F2}");
        }

        // ============================================================
        // Part 6: Collection Demonstrations
        // ============================================================

        public void DemonstrateCollections()
        {
            Console.WriteLine("\n--- COLLECTION OPERATIONS (Part 6) ---");

            if (_patients.Count == 0)
            {
                Console.WriteLine("No patients. Register first.");
                return;
            }

            DemonstrateList();
            DemonstrateDictionary();
            DemonstrateQueue();
            DemonstrateStack();
            DemonstrateHashtable();
            DemonstrateSortedList();
        }

        private void DemonstrateList()
        {
            Console.WriteLine("\n[1] List<Patient>");

            List<Patient> list = new List<Patient>(_patients);

            // Add
            var temp = new Patient { PatientId = "TEMP", PatientName = "Temp Patient",
                Age = 25, Department = "General", ConsultationFee = 100, Priority = "Routine" };
            list.Add(temp);
            Console.WriteLine($"  Add    : '{temp.PatientName}'. Count = {list.Count}");

            // Update
            string orig = list[0].Department;
            list[0].Department = orig + " (updated)";
            Console.WriteLine($"  Update : First patient dept = {list[0].Department}");
            list[0].Department = orig;

            // Remove
            list.Remove(temp);
            Console.WriteLine($"  Remove : '{temp.PatientName}' removed. Count = {list.Count}");

            // Display
            Console.WriteLine("  Display:");
            foreach (var p in list)
                Console.WriteLine($"    {p.PatientId}: {p.PatientName}");
        }

        private void DemonstrateDictionary()
        {
            Console.WriteLine("\n[2] Dictionary<string, Patient>");

            Dictionary<string, Patient> dict = new Dictionary<string, Patient>();
            foreach (var p in _patients) dict[p.PatientId] = p;
            Console.WriteLine($"  Add    : {dict.Count} patients. Key = PatientId");

            dict["DICT_VIP"] = new Patient { PatientId = "DICT_VIP", PatientName = "VIP" };
            Console.WriteLine($"  Update : Added 'DICT_VIP'. Count = {dict.Count}");

            dict.Remove("DICT_VIP");
            Console.WriteLine($"  Remove : 'DICT_VIP' removed. Count = {dict.Count}");

            Console.WriteLine("  Display:");
            foreach (var kv in dict)
                Console.WriteLine($"    {kv.Key} => {kv.Value.PatientName}");
        }

        private void DemonstrateQueue()
        {
            Console.WriteLine("\n[3] Queue<Patient>  (FIFO)");

            Queue<Patient> queue = new Queue<Patient>();
            foreach (var p in _patients) { queue.Enqueue(p); Console.WriteLine($"  Enqueue: {p.PatientName}"); }

            if (queue.Count > 0) Console.WriteLine($"  Peek   : {queue.Peek().PatientName}");
            if (queue.Count > 0) Console.WriteLine($"  Dequeue: {queue.Dequeue().PatientName}. Remaining = {queue.Count}");

            Console.WriteLine("  Display:");
            foreach (var p in queue) Console.WriteLine($"    {p.PatientName}");
        }

        private void DemonstrateStack()
        {
            Console.WriteLine("\n[4] Stack<Patient>  (LIFO)");

            Stack<Patient> stack = new Stack<Patient>();
            foreach (var p in _patients) { stack.Push(p); Console.WriteLine($"  Push   : {p.PatientName}"); }

            if (stack.Count > 0) Console.WriteLine($"  Peek   : {stack.Peek().PatientName}");
            if (stack.Count > 0) Console.WriteLine($"  Pop    : {stack.Pop().PatientName}. Remaining = {stack.Count}");

            Console.WriteLine("  Display:");
            foreach (var p in stack) Console.WriteLine($"    {p.PatientName}");
        }

        private void DemonstrateHashtable()
        {
            Console.WriteLine("\n[5] Hashtable");

            Hashtable ht = new Hashtable();
            foreach (var p in _patients) ht[p.PatientId] = $"{p.PatientName} | {p.ConsultationFee:F2}";
            Console.WriteLine($"  Add    : {ht.Count} entries");

            if (_patients.Count > 0)
            {
                ht[_patients[0].PatientId] = ht[_patients[0].PatientId] + " | VIP";
                Console.WriteLine($"  Update : {_patients[0].PatientId} updated");
            }

            ht["HT_TEMP"] = "Temp";
            ht.Remove("HT_TEMP");
            Console.WriteLine($"  Remove : temp entry removed. Count = {ht.Count}");

            Console.WriteLine("  Display:");
            foreach (DictionaryEntry e in ht)
                Console.WriteLine($"    {e.Key} => {e.Value}");
        }

        private void DemonstrateSortedList()
        {
            Console.WriteLine("\n[6] SortedList<string, string>");

            SortedList<string, string> sl = new SortedList<string, string>();
            foreach (var p in _patients)
                if (!sl.ContainsKey(p.PatientId)) sl.Add(p.PatientId, p.PatientName);
            Console.WriteLine($"  Add    : {sl.Count} entries (auto-sorted by key)");

            if (sl.Count > 0)
            {
                sl[sl.Keys[0]] = sl[sl.Keys[0]] + " (VIP)";
                Console.WriteLine($"  Update : {sl.Keys[0]} updated");
            }

            sl["SL_ZZZ"] = "Temp";
            sl.Remove("SL_ZZZ");
            Console.WriteLine($"  Remove : temp removed. Count = {sl.Count}");

            Console.WriteLine("  Display:");
            foreach (var kv in sl) Console.WriteLine($"    {kv.Key} => {kv.Value}");
        }

        // ============================================================
        // Part 7: Search
        // ============================================================

        public void SearchById(string id)
        {
            Console.WriteLine($"\n--- SEARCH BY ID: '{id}' ---");
            try
            {
                if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("ID cannot be empty.");

                Patient? result = null;
                foreach (var p in _patients)
                    if (p.PatientId.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase))
                    { result = p; break; }

                if (result == null)
                    Console.WriteLine("Not found.");
                else
                {
                    Console.WriteLine("Found:");
                    DisplayPatient(result);
                }
            }
            catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
        }

        public void SearchByName(string name)
        {
            Console.WriteLine($"\n--- SEARCH BY NAME: '{name}' ---");
            try
            {
                if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.");

                var results = new List<Patient>();
                foreach (var p in _patients)
                    if (p.PatientName.Contains(name.Trim(), StringComparison.OrdinalIgnoreCase))
                        results.Add(p);

                if (results.Count == 0)
                    Console.WriteLine("Not found.");
                else
                {
                    Console.WriteLine($"Found {results.Count} patient(s):");
                    foreach (var p in results) DisplayPatient(p);
                }
            }
            catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
        }

        // ============================================================
        // Part 7: Sort
        // ============================================================

        public void SortByName()
        {
            Console.WriteLine("\n--- SORTED BY NAME (Bubble Sort, Ascending) ---");
            if (_patients.Count == 0) { Console.WriteLine("No patients."); return; }

            List<Patient> copy = new List<Patient>(_patients);
            int n = copy.Count;
            for (int i = 0; i < n - 1; i++)
                for (int j = 0; j < n - i - 1; j++)
                    if (string.Compare(copy[j].PatientName, copy[j+1].PatientName,
                                       StringComparison.OrdinalIgnoreCase) > 0)
                        (copy[j], copy[j+1]) = (copy[j+1], copy[j]);

            int no = 1;
            foreach (var p in copy)
                Console.WriteLine($"  {no++}. {p.PatientName,-20} | {p.Department,-15} | {p.ConsultationFee:F2}");
        }

        public void SortByFee()
        {
            Console.WriteLine("\n--- SORTED BY FEE (Descending) ---");
            if (_patients.Count == 0) { Console.WriteLine("No patients."); return; }

            var sorted = _patients.OrderByDescending(p => p.ConsultationFee).ToList();
            int no = 1;
            foreach (var p in sorted)
                Console.WriteLine($"  {no++}. {p.PatientName,-20} | {p.ConsultationFee,10:F2} | {p.Priority}");
        }

        // ============================================================
        // Part 9: LINQ Queries
        // ============================================================

        public void RunLinqQueries()
        {
            Console.WriteLine("\n--- LINQ QUERIES (Part 9) ---");
            if (_patients.Count == 0) { Console.WriteLine("No patients. Register first."); return; }

            double avg = _patients.Average(p => p.ConsultationFee);

            // 1. Query Syntax - Admitted patients
            Console.WriteLine("\n[1] Query Syntax - Admitted Patients:");
            var q1 = from p in _patients where p.IsAdmitted select p;
            Print(q1);

            // 2. Method Syntax - Critical priority
            Console.WriteLine("\n[2] Method Syntax - Critical Priority:");
            var q2 = _patients.Where(p => p.Priority == "Critical").ToList();
            Print(q2);

            // 3. Query Syntax - Above average fee
            Console.WriteLine($"\n[3] Query Syntax - Fee Above Average ({avg:F2}):");
            var q3 = from p in _patients
                     where p.ConsultationFee > avg
                     orderby p.ConsultationFee descending
                     select p;
            Print(q3);

            // 4. Method Syntax - Sort by fee
            Console.WriteLine("\n[4] Method Syntax - Sorted by Fee (Ascending):");
            var q4 = _patients.OrderBy(p => p.ConsultationFee).ToList();
            Print(q4);

            // 5. Highest fee patient
            Console.WriteLine("\n[5] Patient with Highest Fee:");
            var top = _patients.OrderByDescending(p => p.ConsultationFee).FirstOrDefault();
            if (top != null)
                Console.WriteLine($"  {top.PatientName} - {top.ConsultationFee:F2} ({top.Priority})");

            // 6. Query Syntax - Group by priority
            Console.WriteLine("\n[6] Query Syntax - Grouped by Priority:");
            var q6 = from p in _patients group p by p.Priority into g orderby g.Key select g;
            foreach (var grp in q6)
            {
                Console.WriteLine($"  {grp.Key} ({grp.Count()}):");
                foreach (var p in grp)
                    Console.WriteLine($"    - {p.PatientName} | {p.ConsultationFee:F2}");
            }

            // Summary
            Console.WriteLine($"\nSummary:");
            Console.WriteLine($"  Total    : {_patients.Count}");
            Console.WriteLine($"  Admitted : {_patients.Count(p => p.IsAdmitted)}");
            Console.WriteLine($"  Avg Fee  : {avg:F2}");
            Console.WriteLine($"  Max Fee  : {_patients.Max(p => p.ConsultationFee):F2}");
            Console.WriteLine($"  Min Fee  : {_patients.Min(p => p.ConsultationFee):F2}");
        }

        private static void Print(IEnumerable<Patient> list)
        {
            bool any = false;
            foreach (var p in list)
            {
                Console.WriteLine($"  - {p.PatientName,-20} | {p.Department,-14} | {p.ConsultationFee:F2} | {p.Priority}");
                any = true;
            }
            if (!any) Console.WriteLine("  (none)");
        }
    }
}
