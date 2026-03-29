using ApproveAppForm.Data;
using ApproveAppForm.Models;
using Microsoft.EntityFrameworkCore;

namespace ApproveAppForm.Repository;
public class ApprovalFormRepository : BaseRepository<ApproveTransactionEntity>, IApprovalFormRepository
{
    public ApprovalFormRepository(AppDbContext db) : base(db) { }
    public new List<ApproveTransactionEntity> GetAll()
    {
        return _context.approveTransactions
            .Include(t => t.approveStatus)
            .ToList();
    }
}
