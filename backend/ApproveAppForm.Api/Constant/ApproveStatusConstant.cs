using ApproveAppForm.Enum;

namespace ApproveAppForm.Constant
{
    public static class ApproveStatusConstant
    {
        public static readonly List<int> All = new()
        {
            (int)ApproveStatusEnum.PENDING,
            (int)ApproveStatusEnum.APPROVED,
            (int)ApproveStatusEnum.REJECTED,
        };
    }
}
