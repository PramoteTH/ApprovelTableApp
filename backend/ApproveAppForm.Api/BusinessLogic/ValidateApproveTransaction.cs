using ApproveAppForm.Constant;
using ApproveAppForm.Models;

namespace ApproveAppForm.BusinessLogic
{
    public static class ValidateApproveTransaction
    {
        public static void ValidateCreateTransaction(CreateApproveRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.detail))
            {
                throw new ValidationException("กรุณากรอก detail ให้ถูกต้อง");
            }
            if (request.status == null || request.status == 0)
            {
                throw new ValidationException("กรุณากรอก status ให้ถูกต้อง");
            }
            if (!ApproveStatusConstant.All.Contains(request.status))
            {
                throw new ValidationException("ไม่พบ status ที่กำหนด");
            }
        }
        public static void ValidateUpdateTransaction(UpdateApproveRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.remark))
            {
                throw new ValidationException("กรุณากรอก remark ให้ถูกต้อง");
            }
            if (request.approveTransactionIds == null || request.approveTransactionIds.Count == 0)
            {
                throw new ValidationException("กรุณากรอก approveTransactionIds ให้ถูกต้อง");
            }
            if (!ApproveStatusConstant.All.Contains(request.status))
            {
                throw new ValidationException("ไม่พบ status ที่กำหนด");
            }
        }
    }
}
