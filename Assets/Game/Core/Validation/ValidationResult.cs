
using System.Collections.Generic;

namespace Game.Validation
{
    public sealed class ValidationResult
    {
        private readonly List<ValidationIssue> _issues = new List<ValidationIssue>();

        public IReadOnlyList<ValidationIssue> Issues => _issues;
        public bool IsValid => _issues.Count == 0;

        public void Add(ValidationIssueCode code, string path, string message)
        {
            _issues.Add(new ValidationIssue(code, path, message));
        }
    }
}
