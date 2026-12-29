using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LMS_LeaveRequest_Management.Models
{
    public class LMS_LeaveBalances
    {
        [Key]
        public int BalanceId { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required]
        public int LeaveTypeId { get; set; }
        [Required]
        public int CalendarYearId { get; set; }
        [Required]
        [Column(TypeName = "decimal(6,2)")]
        public decimal AllocatedDays { get; set; }
        [Column(TypeName = "decimal(6,2)")]
        public decimal UsedDays { get; set; } = 0;
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
