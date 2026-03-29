using ApproveAppForm.Models;
using Microsoft.EntityFrameworkCore;

namespace ApproveAppForm.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<ApproveTransactionEntity> approveTransactions { get; set; }
    public DbSet<ApproveStatusEntity> approveStatuses { get; set; }

}