using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManger.Domain.Models
{
    public class Attendance
    {
        public Student Student { get; set; }
        public DateTime EnterDate { get; set; }
        public DateTime ExitDate { get; set; }
        public int ParticimationMinutes { get; set; }
        public int WaitingMinutes { get; set; }
    }
}
