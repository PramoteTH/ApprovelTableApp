using ApproveAppForm.BusinessFlow;
using ApproveAppForm.Models;
using ApproveAppForm.Repository;
using Moq;
using ValidationException = ApproveAppForm.BusinessLogic.ValidationException;

namespace ApproveAppForm.Tests.BusinessFlow;

[TestClass]
public class ApproveTransactionBusinessFlowTest
{
    private Mock<IApprovalFormRepository> _mockFormRepo;
    private Mock<IApprovalStatusRepository> _mockStatusRepo;
    private ApproveTransactionBusinessFlow _businessFlow;

    [TestInitialize]
    public void Setup()
    {
        _mockFormRepo = new Mock<IApprovalFormRepository>();
        _mockStatusRepo = new Mock<IApprovalStatusRepository>();
        _businessFlow = new ApproveTransactionBusinessFlow(_mockFormRepo.Object, _mockStatusRepo.Object);
    }

    // ── GetAllTransaction ──────────────────────────────────────────────────

    [TestMethod]
    public void GetAllTransaction_ShouldReturnAllTransactions()
    {
        var expected = new List<ApproveTransactionEntity>
        {
            new() { id = 1, detail = "test1", status = 1 },
            new() { id = 2, detail = "test2", status = 2 }
        };
        _mockFormRepo.Setup(r => r.GetAll()).Returns(expected);

        var result = _businessFlow.GetAllTransaction();

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void GetAllTransaction_NoData_ShouldReturnEmptyList()
    {
        _mockFormRepo.Setup(r => r.GetAll()).Returns(new List<ApproveTransactionEntity>());

        var result = _businessFlow.GetAllTransaction();

        Assert.AreEqual(0, result.Count);
    }

    // ── CreateTransaction ──────────────────────────────────────────────────

    [TestMethod]
    public void CreateTransaction_ValidRequest_ShouldReturnCreatedEntity()
    {
        var request = new CreateApproveRequest { detail = "ขออนุมัติ", status = 1 };
        var expected = new ApproveTransactionEntity { id = 1, detail = "ขออนุมัติ", status = 1 };
        _mockStatusRepo.Setup(r => r.GetAll()).Returns(new List<ApproveStatusEntity>());
        _mockFormRepo.Setup(r => r.Create(It.IsAny<ApproveTransactionEntity>())).Returns(expected);

        var result = _businessFlow.CreateTransaction(request);

        Assert.AreEqual(expected.id, result.id);
        Assert.AreEqual(expected.detail, result.detail);
    }

    [TestMethod]
    public void CreateTransaction_DetailEmpty_ShouldThrowValidationException()
    {
        var request = new CreateApproveRequest { detail = "", status = 1 };

        Assert.ThrowsExactly<ValidationException>(() =>
            _businessFlow.CreateTransaction(request));
        _mockFormRepo.Verify(r => r.Create(It.IsAny<ApproveTransactionEntity>()), Times.Never);
    }

    [TestMethod]
    public void CreateTransaction_InvalidStatus_ShouldThrowValidationException()
    {
        var request = new CreateApproveRequest { detail = "ขออนุมัติ", status = 99 };

        Assert.ThrowsExactly<ValidationException>(() =>
            _businessFlow.CreateTransaction(request));
        _mockFormRepo.Verify(r => r.Create(It.IsAny<ApproveTransactionEntity>()), Times.Never);
    }

    // ── UpdateTransaction ──────────────────────────────────────────────────

    [TestMethod]
    public void UpdateTransaction_ValidRequest_ShouldReturnUpdatedEntities()
    {
        var request = new UpdateApproveRequest
        {
            approveTransactionIds = new List<int> { 1, 2 },
            remark = "อนุมัติแล้ว",
            status = 2
        };
        var entities = new List<ApproveTransactionEntity>
        {
            new() { id = 1, status = 1, remark = "" },
            new() { id = 2, status = 1, remark = "" }
        };
        _mockFormRepo.Setup(r => r.GetByIds(request.approveTransactionIds)).Returns(entities);
        _mockFormRepo.Setup(r => r.UpdateAll(It.IsAny<List<ApproveTransactionEntity>>())).Returns(entities);

        var result = _businessFlow.UpdateTransaction(request);

        Assert.AreEqual(2, result.Count);
        _mockFormRepo.Verify(r => r.UpdateAll(It.IsAny<List<ApproveTransactionEntity>>()), Times.Once);
    }

    [TestMethod]
    public void UpdateTransaction_IdsNotFound_ShouldThrowValidationException()
    {
        var request = new UpdateApproveRequest
        {
            approveTransactionIds = new List<int> { 999 },
            remark = "อนุมัติแล้ว",
            status = 2
        };
        _mockFormRepo.Setup(r => r.GetByIds(request.approveTransactionIds))
                     .Returns(new List<ApproveTransactionEntity>());

        var ex = Assert.ThrowsExactly<ValidationException>(() =>
            _businessFlow.UpdateTransaction(request));
        Assert.AreEqual("ไม่พบ approve ที่ต้องการอัพเดทสถานะ", ex.Message);
        _mockFormRepo.Verify(r => r.UpdateAll(It.IsAny<List<ApproveTransactionEntity>>()), Times.Never);
    }

    [TestMethod]
    public void UpdateTransaction_RemarkEmpty_ShouldThrowValidationException()
    {
        var request = new UpdateApproveRequest
        {
            approveTransactionIds = new List<int> { 1 },
            remark = "",
            status = 2
        };

        Assert.ThrowsExactly<ValidationException>(() =>
            _businessFlow.UpdateTransaction(request));
        _mockFormRepo.Verify(r => r.UpdateAll(It.IsAny<List<ApproveTransactionEntity>>()), Times.Never);
    }

    [TestMethod]
    public void UpdateTransaction_ShouldSetStatusAndRemarkOnAllEntities()
    {
        var request = new UpdateApproveRequest
        {
            approveTransactionIds = new List<int> { 1, 2 },
            remark = "อนุมัติแล้ว",
            status = 2
        };
        var entities = new List<ApproveTransactionEntity>
        {
            new() { id = 1, status = 1 },
            new() { id = 2, status = 1 }
        };
        _mockFormRepo.Setup(r => r.GetByIds(request.approveTransactionIds)).Returns(entities);
        _mockFormRepo.Setup(r => r.UpdateAll(It.IsAny<List<ApproveTransactionEntity>>()))
                     .Returns((List<ApproveTransactionEntity> e) => e);

        _businessFlow.UpdateTransaction(request);

        Assert.IsTrue(entities.All(e => e.status == 2));
        Assert.IsTrue(entities.All(e => e.remark == "อนุมัติแล้ว"));
        Assert.IsTrue(entities.All(e => e.updatedAt != null));
    }
}
