namespace SmartLibrary
{
    // Returned by DatabaseManager for business operations (borrow, renew, return...).
    // Success=false means a business rule stopped the action; Message explains why.
    public class OperationResult
    {
        public bool Success { get; private set; }
        public string Message { get; private set; }
        public string Value { get; private set; }

        public OperationResult(bool success, string message, string value = null)
        {
            Success = success;
            Message = message;
            Value = value;
        }
    }
}
