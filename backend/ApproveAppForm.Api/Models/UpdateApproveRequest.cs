namespace ApproveAppForm.Models
{
    public class UpdateApproveRequest
    {
        public List<int> approveTransactionIds {  get; set; }
        public string remark { get; set; }
        public int status { get; set; }
    }
}
