using ApproveAppForm.BusinessLogic;
using ApproveAppForm.Models;

namespace ApproveAppForm.Tests.BusinessLogic;

[TestClass]
public class ApproveTransactionBusinessLogicTest
{
    [TestMethod]
    public void MappingCreateApproveTransaction_ShouldMapAllFieldsCorrectly()
    {
        var request = new CreateApproveRequest
        {
            detail = "ขออนุมัติจัดซื้อ",
            remark = "รายละเอียดเพิ่มเติม",
            status = 1
        };

        var result = ApproveTransactionBusinessLogic.MappingCreateApproveTransaction(request);

        Assert.AreEqual(request.detail, result.detail);
        Assert.AreEqual(request.remark, result.remark);
        Assert.AreEqual(request.status, result.status);
    }

    [TestMethod]
    public void MappingCreateApproveTransaction_CreatedAt_ShouldBeUtcNow()
    {
        var request = new CreateApproveRequest { detail = "test", status = 1 };
        var before = DateTime.UtcNow;

        var result = ApproveTransactionBusinessLogic.MappingCreateApproveTransaction(request);

        var after = DateTime.UtcNow;
        Assert.IsTrue(result.createdAt >= before && result.createdAt <= after);
    }

    [TestMethod]
    public void MappingCreateApproveTransaction_UpdatedAt_ShouldBeNull()
    {
        var request = new CreateApproveRequest { detail = "test", status = 1 };

        var result = ApproveTransactionBusinessLogic.MappingCreateApproveTransaction(request);

        Assert.IsNull(result.updatedAt);
    }
}
