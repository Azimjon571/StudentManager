using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentManger.Domain.Models;

namespace StudentManager.Infrastructure.Data
{
    public class DbContext
    {
        public List<Student> Students { get; set; }
        public Teacher Teachers { get; set; }
        public DbContext() 
        { 
            this.Students = new List<Student>();
            this.Teachers = new Teacher();
        }
    }
}
