using ApproveAppForm.BusinessLogic;
using ApproveAppForm.Models;
using ValidationException = ApproveAppForm.BusinessLogic.ValidationException;

namespace ApproveAppForm.Tests.BusinessLogic;

[TestClass]
public class ValidateUpdateTransactionTest
{
    [TestMethod]
    public void ValidateUpdateTransaction_ValidRequest_ShouldNotThrow()
    {
        UpdateApproveRequest request = new UpdateApproveRequest
        {
            remark = "อนุมัติแล้ว",
            approveTransactionIds = new List<int> { 1, 2 },
            status = 2
        };
        ValidateApproveTransaction.ValidateUpdateTransaction(request);
    }

    [TestMethod]
    public void ValidateUpdateTransaction_RemarkEmpty_ShouldThrowValidationException()
    {
        UpdateApproveRequest request = new UpdateApproveRequest
        {
            remark = "",
            approveTransactionIds = new List<int> { 1 },
            status = 2
        };
        ValidationException ex = Assert.ThrowsExactly<ValidationException>(() =>
            ValidateApproveTransaction.ValidateUpdateTransaction(request));
        Assert.AreEqual("กรุณากรอก remark ให้ถูกต้อง", ex.Message);
    }

    [TestMethod]
    public void ValidateUpdateTransaction_RemarkWhitespace_ShouldThrowValidationException()
    {
        UpdateApproveRequest request = new UpdateApproveRequest
        {
            remark = "   ",
            approveTransactionIds = new List<int> { 1 },
            status = 2
        };
        ValidationException ex = Assert.ThrowsExactly<ValidationException>(() =>
            ValidateApproveTransaction.ValidateUpdateTransaction(request));
        Assert.AreEqual("กรุณากรอก remark ให้ถูกต้อง", ex.Message);
    }

    [TestMethod]
    public void ValidateUpdateTransaction_ApproveTransactionIdsNull_ShouldThrowValidationException()
    {
        UpdateApproveRequest request = new UpdateApproveRequest
        {
            remark = "อนุมัติแล้ว",
            approveTransactionIds = null,
            status = 2
        };
        ValidationException ex = Assert.ThrowsExactly<ValidationException>(() =>
            ValidateApproveTransaction.ValidateUpdateTransaction(request));
        Assert.AreEqual("กรุณากรอก approveTransactionIds ให้ถูกต้อง", ex.Message);
    }

    [TestMethod]
    public void ValidateUpdateTransaction_ApproveTransactionIdsEmpty_ShouldThrowValidationException()
    {
        UpdateApproveRequest request = new UpdateApproveRequest
        {
            remark = "อนุมัติแล้ว",
            approveTransactionIds = new List<int>(),
            status = 2
        };
        ValidationException ex = Assert.ThrowsExactly<ValidationException>(() =>
            ValidateApproveTransaction.ValidateUpdateTransaction(request));
        Assert.AreEqual("กรุณากรอก approveTransactionIds ให้ถูกต้อง", ex.Message);
    }

    [TestMethod]
    public void ValidateUpdateTransaction_StatusNotInConstant_ShouldThrowValidationException()
    {
        UpdateApproveRequest request = new UpdateApproveRequest
        {
            remark = "อนุมัติแล้ว",
            approveTransactionIds = new List<int> { 1 },
            status = 99
        };
        ValidationException ex = Assert.ThrowsExactly<ValidationException>(() =>
            ValidateApproveTransaction.ValidateUpdateTransaction(request));
        Assert.AreEqual("ไม่พบ status ที่กำหนด", ex.Message);
    }
}
