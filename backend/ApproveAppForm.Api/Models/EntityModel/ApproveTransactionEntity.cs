using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApproveAppForm.Models
{
    [Table("approve_transaction", Schema = "approve_system")]
    public class ApproveTransactionEntity : IEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int id { get; set; }
        [Column("detail")]
        public string detail { get; set; }
        [Column("remark")]
        public string remark { get; set; }
        [Column("status")]
        public int status { get; set; }
        [Column("created_at")]
        public DateTime createdAt { get; set; }
        [Column("updated_at")]
        public DateTime? updatedAt { get; set; }

        [ForeignKey("status")]
        public ApproveStatusEntity? approveStatus { get; set; }
    }
}
