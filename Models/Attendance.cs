using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class Attendance
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public virtual Employee? Employee { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }

        [Required]
        public string Status { get; set; } = "Present"; // Present, Absent, Leave, HalfDay
    }
}
