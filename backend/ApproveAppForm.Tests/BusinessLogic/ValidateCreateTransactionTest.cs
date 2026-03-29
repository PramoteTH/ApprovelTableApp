using ApproveAppForm.BusinessLogic;
using ApproveAppForm.Models;
using ValidationException = ApproveAppForm.BusinessLogic.ValidationException;

namespace ApproveAppForm.Tests.BusinessLogic;

[TestClass]
public class ValidateCreateTransactionTest
{
    [TestMethod]
    public void ValidateCreateTransaction_ValidRequest_ShouldNotThrow()
    {
        var request = new CreateApproveRequest { detail = "test detail", status = 1 };
        ValidateApproveTransaction.ValidateCreateTransaction(request);
    }

    [TestMethod]
    public void ValidateCreateTransaction_DetailEmpty_ShouldThrowValidationException()
    {
        var request = new CreateApproveRequest { detail = "", status = 1 };
        var ex = Assert.ThrowsExactly<ValidationException>(() =>
            ValidateApproveTransaction.ValidateCreateTransaction(request));
        Assert.AreEqual("กรุณากรอก detail ให้ถูกต้อง", ex.Message);
    }

    [TestMethod]
    public void ValidateCreateTransaction_DetailWhitespace_ShouldThrowValidationException()
    {
        var request = new CreateApproveRequest { detail = "   ", status = 1 };
        var ex = Assert.ThrowsExactly<ValidationException>(() =>
            ValidateApproveTransaction.ValidateCreateTransaction(request));
        Assert.AreEqual("กรุณากรอก detail ให้ถูกต้อง", ex.Message);
    }

    [TestMethod]
    public void ValidateCreateTransaction_StatusZero_ShouldThrowValidationException()
    {
        var request = new CreateApproveRequest { detail = "test detail", status = 0 };
        var ex = Assert.ThrowsExactly<ValidationException>(() =>
            ValidateApproveTransaction.ValidateCreateTransaction(request));
        Assert.AreEqual("กรุณากรอก status ให้ถูกต้อง", ex.Message);
    }

    [TestMethod]
    public void ValidateCreateTransaction_StatusNotInConstant_ShouldThrowValidationException()
    {
        var request = new CreateApproveRequest { detail = "test detail", status = 99 };
        var ex = Assert.ThrowsExactly<ValidationException>(() =>
            ValidateApproveTransaction.ValidateCreateTransaction(request));
        Assert.AreEqual("ไม่พบ status ที่กำหนด", ex.Message);
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    public void ValidateCreateTransaction_AllValidStatuses_ShouldNotThrow(int status)
    {
        var request = new CreateApproveRequest { detail = "test detail", status = status };
        ValidateApproveTransaction.ValidateCreateTransaction(request);
    }
}
