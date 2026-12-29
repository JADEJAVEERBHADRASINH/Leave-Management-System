using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace LMS_Leave_Configuration.Models
{
    [Index(nameof(TypeName), IsUnique = true)]
    public class LMS_LeaveType
    {
        [Key]
        public int LeaveTypeId { get; set; }
        [Required]
        [MaxLength(50)]
        public string TypeName { get; set; }
        [Required]
        [MaxLength(50)]
        public string CssClass { get; set; }
        public bool IsActive { get; set; } = true;
        [Required]
        public DateTime CreatedAt { get; set; }

    }
}
