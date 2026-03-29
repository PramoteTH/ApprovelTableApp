using ApproveAppForm.BusinessLogic;
using ApproveAppForm.Models;
using ApproveAppForm.Repository;

namespace ApproveAppForm.BusinessFlow
{
    public class ApproveTransactionBusinessFlow
    {
        private readonly IApprovalFormRepository _approvalFormRepository;
        private readonly IApprovalStatusRepository _approvalStatusRepository;
        public ApproveTransactionBusinessFlow(IApprovalFormRepository approvalFormRepository, IApprovalStatusRepository approvalStatusRepository)
        {
            _approvalFormRepository = approvalFormRepository;
            _approvalStatusRepository = approvalStatusRepository;
        }
        public List<ApproveTransactionEntity> GetAllTransaction()
        {
            return _approvalFormRepository.GetAll();
        }
        public ApproveTransactionEntity CreateTransaction(CreateApproveRequest request)
        {
            ValidateApproveTransaction.ValidateCreateTransaction(request);
            ApproveTransactionEntity response = ApproveTransactionBusinessLogic.MappingCreateApproveTransaction(request);
            List<ApproveStatusEntity> status = _approvalStatusRepository.GetAll();
            response = _approvalFormRepository.Create(response);
            return response;
        }
        public List<ApproveTransactionEntity> UpdateTransaction(UpdateApproveRequest request)
        {
            List<ApproveTransactionEntity> response = new();
            ValidateApproveTransaction.ValidateUpdateTransaction(request);
            response = _approvalFormRepository.GetByIds(request.approveTransactionIds);
            if (response.Count > 0)
            {
                DateTime updatedAt = DateTime.UtcNow;
                response.ForEach(a =>
                {
                    a.status = request.status;
                    a.remark = request.remark;
                    a.updatedAt = updatedAt;
                });
                response = _approvalFormRepository.UpdateAll(response);
            }
            else
            {
                throw new ValidationException("ไม่พบ approve ที่ต้องการอัพเดทสถานะ");
            }
            return response;
        }
    }
}
