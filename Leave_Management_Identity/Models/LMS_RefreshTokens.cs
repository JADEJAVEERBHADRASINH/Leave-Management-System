using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LMS_Identity.Models
{
    [Index(nameof(TokenHash), IsUnique = true)]
    public class LMS_RefreshTokens
    {
        [Key]
        public int RefreshTokenId { get; set; }
        [Required]
        public int UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public LMS_Users? User { get; set; }
        [Required]
        [MaxLength(50)]
        public string TokenHash { get; set; } = string.Empty;
        [Required]
        public DateTime ExpiryDate { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RevokedAt { get; set; }
    }
}
