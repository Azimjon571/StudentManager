using StudentManager.Application.Services;
using StudentManger.Domain.Models;

namespace Management.Application
{
    public class Program
    {
        static void Main(string[] args)
        {
            StudentManagerService studentManagerService = new StudentManagerService();
            TeacherService teacherService = new TeacherService();
            Student student = new Student();
            Console.WriteLine("Assalomu Aleykum bizming Student Managament loyihamizga xush kelibsiz");
            bool isRunning = true;

            do
            {
                Console.WriteLine("Bizda quyidagi imkoniyatlar mavjud:");
                Console.WriteLine("1)Student qo`shish");
                Console.WriteLine("2)Student qiymatini o`zgartirish");
                Console.WriteLine("3)Student qidiring ID bo`yicha");
                Console.WriteLine("4)Student ro`yhatini chiqarish");
                Console.WriteLine("5)Studentni o`chirish");
                Console.WriteLine("6)Chiqish");

                int choice = Convert.ToInt32(Console.ReadLine());
                int Id;
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Student ID sini kiriting:");
                        Id = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Ism kiriting:");
                        string firstName = Console.ReadLine();
                        Console.WriteLine("Familiya kiriting:");
                        string lastName = Console.ReadLine();
                        studentManagerService.AddStudent(Id, firstName, lastName);
                        Console.WriteLine("Student muvaffaqiyatli qo`shildi.");
                        break;

                    case 2:
                        Console.WriteLine("Student ID sini kiriting:");
                        Id = Convert.ToInt32(Console.ReadLine());
                        int studentId = studentManagerService.GetStudentById(Id).Id;

                        if (studentId == null)
                        {
                            Console.WriteLine("Student topilmadi");
                            continue;
                        }

                        Console.WriteLine("Yangi ism kiriting:");
                        string newFirstName = Console.ReadLine();
                        Console.WriteLine("Yangi familiya kiriting:");
                        string newLastName = Console.ReadLine();

                        student.FirstName = newFirstName;
                        student.LastName = newLastName;
                        studentManagerService.UpdateStudent(student);
                        Console.WriteLine("Student Muvaffaqiyatli o`zgardi");
                        break;

                    case 3:
                        Console.WriteLine("Student ID sini kiriting:");
                        Id = Convert.ToInt32(Console.ReadLine());
                        var studentById = studentManagerService.GetStudentById(Id);
                        if (studentById == null)
                        {
                            Console.WriteLine("Student topilmadi");
                            continue;
                        }
                        Console.WriteLine($"ID: {studentById.Id}, Ism: {studentById.FirstName}, Familiya: {studentById.LastName}");
                        break;

                    case 4:
                        List<Student> allStudents = studentManagerService.GetAllStudents();
                        foreach (var stud in allStudents)
                        {
                            Console.WriteLine($"ID: {stud.Id}, Ism: {stud.FirstName}, Familiya: {stud.LastName}");
                        }
                        break;

                    case 5:
                        Console.WriteLine("Student ID sini kiriting:");
                        Id = Convert.ToInt32(Console.ReadLine());
                        var studentToRemove = studentManagerService.GetStudentById(Id);
                        if (studentToRemove == null)
                        {
                            Console.WriteLine("Student topilmadi");
                            continue;
                        }
                        Console.WriteLine("Student muvaffaqiyatli o`chirildi.");
                        break;

                    case 6:
                        Console.WriteLine("Dasturdan chiqildi.");
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Noto`g`ri tanlov");
                        break;
                }
            } while (isRunning);
        }
    }
}
