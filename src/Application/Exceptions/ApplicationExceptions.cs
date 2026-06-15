namespace SusheelaAssessment.Application.Exceptions;

/// <summary>
/// Exception thrown when a resource is not found
/// </summary>
public class ResourceNotFoundException : Exception
{
    public string? ResourceName { get; set; }
    public string? ResourceId { get; set; }

    public ResourceNotFoundException(string message)
        : base(message)
    {
    }

    public ResourceNotFoundException(string resourceName, string resourceId)
        : base($"{resourceName} with id {resourceId} not found")
    {
        ResourceName = resourceName;
        ResourceId = resourceId;
    }
}

/// <summary>
/// Exception thrown when validation fails
/// </summary>
public class ValidationException : Exception
{
    public Dictionary<string, string[]> Failures { get; set; }

    public ValidationException()
        : base("One or more validation failures have occurred.")
    {
        Failures = new Dictionary<string, string[]>();
    }

    public ValidationException(string message)
        : base(message)
    {
        Failures = new Dictionary<string, string[]>();
    }

    public ValidationException(Dictionary<string, string[]> failures)
        : base("One or more validation failures have occurred.")
    {
        Failures = failures;
    }

    public void AddFailure(string property, string[] messages)
    {
        if (Failures.ContainsKey(property))
        {
            Failures[property] = Failures[property].Concat(messages).ToArray();
        }
        else
        {
            Failures.Add(property, messages);
        }
    }
}

/// <summary>
/// Exception thrown when an operation is not allowed
/// </summary>
public class InvalidOperationException : Exception
{
    public string? Code { get; set; }

    public InvalidOperationException(string message)
        : base(message)
    {
    }

    public InvalidOperationException(string code, string message)
        : base(message)
    {
        Code = code;
    }
}

/// <summary>
/// Exception thrown when a duplicate resource is found
/// </summary>
public class DuplicateResourceException : Exception
{
    public string? ResourceName { get; set; }
    public string? ResourceIdentifier { get; set; }

    public DuplicateResourceException(string message)
        : base(message)
    {
    }

    public DuplicateResourceException(string resourceName, string resourceIdentifier)
        : base($"A {resourceName} with identifier {resourceIdentifier} already exists")
    {
        ResourceName = resourceName;
        ResourceIdentifier = resourceIdentifier;
    }
}
