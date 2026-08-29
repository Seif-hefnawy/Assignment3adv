namespace Assignment3adv
{
     class Program
    {
        static void Main(string[] args)
        {
            #region Question 1 
            Console.WriteLine(" Ex 1 : Student Grade Manager");

            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

            Console.WriteLine($"Grades : {string.Join(", ", grades)}");
            Console.WriteLine($"Count : {grades.Count}, First:{grades.First()}, Last : {grades.Last()}");

            grades.Sort();
            Console.WriteLine($"Sorted : {string.Join(", ", grades)}");

            int firstAbove = grades.First(g => g > 90);
            Console.WriteLine($"first grade above 90: {firstAbove}");

            var failingGrades = grades.Where(g => g < 75).ToList();
            Console.WriteLine($"Failing grades < 75 : {string.Join(" , ", grades)}");

            bool has100 = grades.Any(g => g == 100);
            Console.WriteLine($"upper 100 ? {has100}");

            List<string> gradeStrings = grades.Select(g => $"Grade : {g}").ToList();
            Console.WriteLine($"Grades Strings : {string.Join(", ", gradeStrings)}");

            Console.WriteLine("---------------------------------------------------");

            #endregion

            #region Question 2 
            Console.WriteLine("Ex 2 : Leaderboard ");

            SortedDictionary<int, string> Leaderboard = new SortedDictionary<int, string>
            {
                { 500, "Ahmed" },
                { 200, "Sara" },
                { 800, "Ali" },
                { 350, "Mona" }
            };

            Console.WriteLine("Leaderboard (sorted by score) : ");

            foreach (var kvp in Leaderboard)
            {
                Console.WriteLine($"{kvp.Key} -> {kvp.Value}");
            }

            var firstEntry = Leaderboard.First();
            Console.WriteLine($"First Key : {firstEntry.Key} , FirstValue : {firstEntry.Value}");
            Console.WriteLine($"Score 500 exist ? {Leaderboard.ContainsKey(500)}");

            if (Leaderboard.TryGetValue(999, out string player999))

                Console.WriteLine($"player with score 999 {player999}");

            else
                Console.WriteLine("Player with score 999 : Not Found");

            Leaderboard.Remove(200);
            Console.WriteLine("after removing score 200 : ");
            foreach (var kvp in Leaderboard)
                Console.WriteLine($"{kvp.Key} -> {kvp.Value}");
            Console.WriteLine("---------------------------------");
            #endregion

            #region Ques 3
            Console.WriteLine(" Ex 3: Phone Book ");

            Dictionary<string, string> phoneBook = new Dictionary<string, string>();
            phoneBook.Add("Ahmed", "01001234567");
            phoneBook.Add("Sara", "01007654321");
            phoneBook.Add("Ali", "01005556666");
            phoneBook.Add("Mona", "01009998888");

            
            phoneBook["Khalid"] = "01001112222";
            Console.WriteLine("Added Khalid using [] syntax.");

            try
            {
                phoneBook.Add("Ahmed", "01009999999");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error using .Add(): {ex.Message}");
            }

            bool addedDuplicate = phoneBook.TryAdd("Ahmed", "01009999999");
            Console.WriteLine($"TryAdd for duplicate 'Ahmed' succeeded? {addedDuplicate}");

            
            if (phoneBook.TryGetValue("Nada", out string nadaNumber))
                Console.WriteLine($"Nada's number: {nadaNumber}");
            else
                Console.WriteLine("Nada: Not Found");

            
            string fallbackNumber = phoneBook.GetValueOrDefault("Nada", "Not Found");
            Console.WriteLine($"GetValueOrDefault for Nada: {fallbackNumber}");

            
            Console.WriteLine($"All Keys: {string.Join(", ", phoneBook.Keys)}");
            Console.WriteLine($"All Values: {string.Join(", ", phoneBook.Values)}");

            Console.WriteLine("-----------------------------------------");
            #endregion

            #region Ques 4 
            Console.WriteLine(" Ex 4: Unique Email Validator");

            
            HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            
            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");

            Console.WriteLine($"Number of unique emails stored: {emails.Count}");
            Console.WriteLine("Explanation: Because the comparer ignores case, 'ahmed@test.com' and 'AHMED@test.com' are considered duplicates. Also 'sara@test.com' and 'Sara@Test.Com' are duplicates (case-insensitive). So only 2 unique emails are stored.");

            
            HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

            
            var unionSet = new HashSet<int>(setA);
            unionSet.UnionWith(setB);
            Console.WriteLine($"Union (A ∪ B): {{ {string.Join(", ", unionSet)} }}");

            var intersectSet = new HashSet<int>(setA);
            intersectSet.IntersectWith(setB);
            Console.WriteLine($"Intersect (A ∩ B): {{ {string.Join(", ", intersectSet)} }}");

            var exceptSet = new HashSet<int>(setA);
            exceptSet.ExceptWith(setB);
            Console.WriteLine($"Except (A - B): {{ {string.Join(", ", exceptSet)} }}");

            
            bool isSubset = new HashSet<int> { 1, 2 }.IsSubsetOf(setA);
            Console.WriteLine($"Is {{1,2}} a subset of A? {isSubset}");

            Console.WriteLine("-----------------------------------------");
            #endregion

            #region Ques 5
            Console.WriteLine("Ex 5: Print Queue Simulator");

            Queue<string> printQueue = new Queue<string>();
            printQueue.Enqueue("Report.pdf");
            printQueue.Enqueue("Invoice.pdf");
            printQueue.Enqueue("Letter.docx");
            printQueue.Enqueue("Resume.pdf");
            printQueue.Enqueue("Photo.jpg");

            Console.WriteLine($"Queue contents: {string.Join(", ", printQueue)}");
            Console.WriteLine($"Count: {printQueue.Count}");

            Console.WriteLine($"Next to print (Peek): {printQueue.Peek()}");

            Console.WriteLine("Processing queue:");
            while (printQueue.Count > 0)
            {
                string doc = printQueue.Dequeue();
                Console.WriteLine($"  Printing: {doc}");
            }

            bool dequeued = printQueue.TryDequeue(out string emptyDoc);
            Console.WriteLine($"TryDequeue on empty queue succeeded? {dequeued} (item: '{emptyDoc ?? "null"}')");

            Console.WriteLine("-----------------------------------------");
            #endregion

            #region Ques 6
            Console.WriteLine(" Ex 6: Browser History (Undo)");

            
            Stack<string> history = new Stack<string>();
            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");

            Console.WriteLine($"Current page (Peek): {history.Peek()}");

            
            Console.WriteLine("Going back 3 times:");
            for (int i = 0; i < 3; i++)
            {
                string leftPage = history.Pop();
                Console.WriteLine($"  Left page: {leftPage}");
            }

            
            Console.WriteLine($"Current page after going back: {history.Peek()}");

            while (history.Count > 0) history.Pop();
            bool popped = history.TryPop(out string emptyPage);
            Console.WriteLine($"TryPop on empty stack succeeded? {popped} (item: '{emptyPage ?? "null"}')");

            Console.WriteLine("-----------------------------------------");
            #endregion 
        }
    }
}
