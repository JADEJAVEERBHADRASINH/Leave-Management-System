using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LMS_LeaveRequest_Management.Models
{
    public class LMS_LeaveRequests
    {
        [Key]
        public int RequestId { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required]
        public int LeaveTypeId { get; set; }
        [Required]
        public int CalendarYearId { get; set; }
        [Required]
        [Column(TypeName = "date")]
        public DateTime StartDate { get; set; }
        [Required]
        [Column(TypeName = "date")]
        public DateTime EndDate { get; set; }
        [Required]
        [Column(TypeName = "decimal(6,2)")]
        public decimal TotalDays { get; set; }
        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;
        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Pending";
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
        [MaxLength(500)]
        public string? RejectionReason { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
