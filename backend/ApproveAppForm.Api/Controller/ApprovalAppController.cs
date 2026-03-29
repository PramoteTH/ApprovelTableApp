using ApproveAppForm.BusinessFlow;
using ApproveAppForm.BusinessLogic;
using ApproveAppForm.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApproveAppForm.Controller
{
    public class ApprovalAppController : ControllerBase
    {
        private ApproveTransactionBusinessFlow _approveTransactionBusinessFlow;
        public ApprovalAppController(ApproveTransactionBusinessFlow approveTransactionBusinessFlow) 
        {
            _approveTransactionBusinessFlow = approveTransactionBusinessFlow;
        }

        [HttpGet("/api/approve/get-all-transaction-approve")]
        public IActionResult GetAllTransaction()
        {
            return Ok(_approveTransactionBusinessFlow.GetAllTransaction());
        }

        [HttpPost("/api/approve/create-transaction-approve")]
        public IActionResult CreateTransaction([FromBody] CreateApproveRequest request)
        {
            try
            {
                ApproveTransactionEntity result = _approveTransactionBusinessFlow.CreateTransaction(request);
                return Ok(result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("/api/approve/update-transaction-approve")]
        public IActionResult UpdateTransaction([FromBody] UpdateApproveRequest request)
        {
            try
            {
                return Ok(_approveTransactionBusinessFlow.UpdateTransaction(request));
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
