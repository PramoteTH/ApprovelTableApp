using ApproveAppForm.Models;

namespace ApproveAppForm.BusinessLogic
{
    public static class ApproveTransactionBusinessLogic
    {
        public static ApproveTransactionEntity MappingCreateApproveTransaction(CreateApproveRequest model)
        {
            return new ApproveTransactionEntity()
            {
                detail = model.detail,
                remark = model.remark,
                status = model.status,
                createdAt = DateTime.UtcNow
            };
        }
    }
}
