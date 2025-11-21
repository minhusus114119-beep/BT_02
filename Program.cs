using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BT_02
{
    internal class Program
    {
        static void PrintStudents(IEnumerable<Student> list, string header)
        {
            Console.WriteLine($"\n{header}");
            if (list == null || !list.Any())
            {
                Console.WriteLine("Khong tim thay hoc sinh nao.");
                return;
            }
            foreach (var student in list)
            {
                Console.WriteLine(student);
            }
        }

        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();
            int n = 0;

            Console.Write("Nhap so luong hoc sinh: ");
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.WriteLine("Nhap khong hop le.");
                Console.Write("Nhap so luong hoc sinh: ");
            }

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nNhap thong tin hoc sinh thu {i + 1}:");

                int id;
                do
                {
                    Console.Write("Id: ");
                } while (!int.TryParse(Console.ReadLine(), out id) || id <= 0);

                Console.Write("Name: ");
                string name = Console.ReadLine();

                int age;
                do
                {
                    Console.Write("Age: ");
                } while (!int.TryParse(Console.ReadLine(), out age) || age <= 0);

                students.Add(new Student { Id = id, Name = name, Age = age });
            }

            PrintStudents(students, "Danh sach toan bo hoc sinh: ");

            var age15to18 = (from s in students
                             where s.Age >= 15 && s.Age <= 18
                             select s).ToList();
            PrintStudents(age15to18, "Hoc sinh co tuoi tu 15 den 18: ");

            var nameStartsWithA = (from s in students
                                   where s.Name != null && s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase)
                                   select s).ToList();
            PrintStudents(nameStartsWithA, "Hoc sinh co ten bat dau bang chu 'A': ");

            int totalAge = students.Sum(s => s.Age);
            Console.WriteLine("\nTong tuoi cua tat ca hoc sinh: ");

            if (students.Any())
            {
                int maxAge = students.Max(s => s.Age);
                var oldestStudents = (from s in students
                                      where s.Age == maxAge
                                      select s).ToList();
                PrintStudents(oldestStudents, "Hoc sinh co tuoi lon nhat: ");
            }
            else
            {
                Console.WriteLine("\nHoc sinh co tuoi lon nhat: ");
            }

            var sortedByAge = (from s in students
                               orderby s.Age ascending
                               select s).ToList();
            PrintStudents(sortedByAge, "Danh sach hoc sinh theo tuoi tang dan:");

            Console.WriteLine("\nHoan thanh. Nhan Enter de thoat.");
            Console.ReadLine();
        }
    }
}
