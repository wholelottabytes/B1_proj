using System.ComponentModel.DataAnnotations;
using SecondTask.Models;

namespace SecondTask.Models
{
    public class UploadedFile
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FileName { get; set; }

        public DateTime UploadedAt { get; set; }

        public DateTime? PeriodStart { get; set; }
        public DateTime? PeriodEnd { get; set; }
        public string? BankName { get; set; }

        public List<AccountRecord> Accounts { get; set; } = new();
    }
}