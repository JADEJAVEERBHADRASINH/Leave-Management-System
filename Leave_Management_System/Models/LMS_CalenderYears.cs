using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LMS_Leave_Configuration.Models
{
    [Index(nameof(CalendarYearName), IsUnique = true)]
    public class LMS_CalenderYears
    {
        [Key]
        public int CalendarYearId { get; set; }
        [Required]
        [MaxLength(50)]
        public string CalendarYearName { get; set; }
        [Required]
        [Column(TypeName = "date")]
        public DateTime StartDate { get; set; }
        [Required]
        [Column(TypeName = "date")]
        public DateTime EndDate { get; set; }
    }
}
