using ApproveAppForm.Data;
using ApproveAppForm.Models;

namespace ApproveAppForm.Repository;
public class ApprovalStatusRepository : BaseRepository<ApproveStatusEntity>, IApprovalStatusRepository
{
    public ApprovalStatusRepository(AppDbContext db) : base(db) { }
}
