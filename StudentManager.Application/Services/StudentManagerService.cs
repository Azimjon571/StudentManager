using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentManager.Infrastructure.Data;
using StudentManger.Domain.Models;

namespace StudentManager.Application.Services
{
    public class StudentManagerService
    {
        public DbContext dbcontext { get; set; }
        public StudentManagerService()
        {
            this.dbcontext = new DbContext();
        }
        public void AddStudent(int id, string firstName, string lastName)
        {
            var student = new Student()
            {
                Id = id,
                FirstName = firstName,
                LastName = lastName
            };
            this.dbcontext.Students.Add(student);
        }
       public List<Student>GetAllStudents()=>
            this.dbcontext.Students.ToList();
        public Student GetStudentById(int id)
        {
            return this.dbcontext.Students.FirstOrDefault(s => s.Id == id);
        }
        public bool UpdateStudent(Student student)
        {
            var existingStudent = dbcontext.Students
        .FirstOrDefault(s => s.Id == student.Id);

            if (existingStudent == null)
            {
                Console.WriteLine("Student topilmadi");
            }

            existingStudent.FirstName = student.FirstName;
            existingStudent.LastName = student.LastName;
            return true;
        }
    }
}
