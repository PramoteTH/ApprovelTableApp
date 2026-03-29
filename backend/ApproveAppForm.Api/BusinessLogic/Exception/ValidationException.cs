namespace ApproveAppForm.BusinessLogic;
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }
}