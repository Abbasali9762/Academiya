using Academiya.Entities;
using AcademyApp.Data;

internal partial class Program
{
    static void Main(string[] args)
    {
        using var context = new AcademyDbContext();

        while (true)
        {
            Console.WriteLine("\n==== MENU ====");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Get Student by Id");
            Console.WriteLine("3. Get All Students (A-Z -- Z-A)");
            Console.WriteLine("4. Delete Student by Id");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Surname: ");
                    string surname = Console.ReadLine();
                    Console.Write("Average: ");
                    double avg = Convert.ToDouble(Console.ReadLine());

                    var student = new Student { Name = name, Surname = surname, Average = avg };
                    context.Students.Add(student);
                    context.SaveChanges();
                    Console.WriteLine("Student added!");
                    break;

                case "2":
                    Console.Write("Enter Id: ");
                    int id = Convert.ToInt32(Console.ReadLine());
                    var s = context.Students.Find(id);
                    if (s != null)
                        Console.WriteLine($"Id:{s.Id} - {s.Name} {s.Surname} ({s.Average})");
                    else
                        Console.WriteLine("Not found!");
                    break;

                case "3":
                    Console.Write(" 1.A-Z ---- 2.Z-A : ");
                    var sortChoice = Console.ReadLine();
                    var list = (sortChoice == "1")
                        ? context.Students.OrderBy(x => x.Name).ToList()
                        : context.Students.OrderByDescending(x => x.Name).ToList();

                    foreach (var st in list)
                        Console.WriteLine($"Id:{st.Id} - {st.Name} {st.Surname} ({st.Average})");
                    break;

                case "4":
                    Console.Write("Enter Id: ");
                    int delId = Convert.ToInt32(Console.ReadLine());
                    var del = context.Students.Find(delId);
                    if (del != null)
                    {
                        context.Students.Remove(del);
                        context.SaveChanges();
                        Console.WriteLine("Student deleted!");
                    }
                    else Console.WriteLine("Not found!");
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Wrong choice!");
                    break;
            }
        }
    }
}
