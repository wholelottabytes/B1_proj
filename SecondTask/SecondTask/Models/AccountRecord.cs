using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecondTask.Models
{
    public class AccountRecord
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("UploadedFile")]
        public int UploadedFileId { get; set; }
        public UploadedFile UploadedFile { get; set; }

        public string AccountNumber { get; set; }
        public decimal IncomingActive { get; set; }
        public decimal IncomingPassive { get; set; }
        public decimal TurnoverDebit { get; set; }
        public decimal TurnoverCredit { get; set; }
        public decimal OutgoingActive { get; set; }
        public decimal OutgoingPassive { get; set; }
    }
}