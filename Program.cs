namespace Linq_Operations_
{
    internal
     class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Marks { get; set; }
    }
    class Program
    {
        static void Main(string[] args)
        {
            var students = new List<Student>
            {
                new Student { Id = 1, Name = "Amit", Marks = 85 },
                new Student { Id = 2, Name = "Rahul", Marks = 60 },
                new Student { Id = 3, Name = "Sneha", Marks = 95 },
                new Student { Id = 4, Name = "Pooja", Marks = 70 },
                new Student { Id = 5, Name = "Karan", Marks = 50 }
            };
            Console.WriteLine("===== Student Management System =====");

            // 1. Display all students
            Console.WriteLine("\nAll Students:");
            students.ForEach(s => Console.WriteLine($"{s.Name} - {s.Marks}"));

            // 2. Filter students (Marks > 70)
            var filtered = students.Where(s => s.Marks > 70);
            Console.WriteLine("\nStudents with Marks > 70:");
            foreach (var s in filtered)
            {
                Console.WriteLine($"{s.Name} - {s.Marks}");
            }

            //  3. Sort students by Marks (Descending)
            var sorted = students.OrderByDescending(s => s.Marks);
            Console.WriteLine("\nStudents Sorted by Marks:");
            foreach (var s in sorted)
            {
                Console.WriteLine($"{s.Name} - {s.Marks}");
            }

            //  4. Filter + Sort together
            var filterSort = students
                .Where(s => s.Marks > 60)
                .OrderByDescending(s => s.Marks);

            Console.WriteLine("\nFiltered + Sorted (Marks > 60):");
            foreach (var s in filterSort)
            {
                Console.WriteLine($"{s.Name} - {s.Marks}");
            }

            // 🔤 5. Sort by Name
            var sortByName = students.OrderBy(s => s.Name);
            Console.WriteLine("\nStudents Sorted by Name:");
            foreach (var s in sortByName)
            {
                Console.WriteLine($"{s.Name} - {s.Marks}");
            }

            //  6. Top 3 Students
            var top3 = students
                .OrderByDescending(s => s.Marks)
                .Take(3);

            Console.WriteLine("\nTop 3 Students:");
            foreach (var s in top3)
            {
                Console.WriteLine($"{s.Name} - {s.Marks}");
            }
        }
    
    }
}
