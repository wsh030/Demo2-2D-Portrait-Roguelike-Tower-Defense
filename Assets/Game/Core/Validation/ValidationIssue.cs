
namespace Game.Validation
{
    public sealed class ValidationIssue 
    {
        public ValidationIssueCode Code { get; }
        public string Path { get; }
        public string Message { get; }

        public ValidationIssue(ValidationIssueCode code, string path, string message)
        {
            Code = code;
            Path = path;
            Message = message;
        }
    }
}
