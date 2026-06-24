using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class LeaveRequest
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public virtual Employee? Employee { get; set; }

        [Required]
        public string Type { get; set; } = "Sick"; // Sick, Casual, Annual

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        public string Reason { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

        public int? ApprovedById { get; set; }
        public virtual Employee? ApprovedBy { get; set; }
    }
}
