namespace Company.ProjectName.Application.Services;

/// <summary>
/// Example service interface for the Application layer.
/// This demonstrates how business logic should be organized.
/// 
/// Pattern: Services in the Application layer provide a clean interface
/// between the API layer (HTTP endpoints) and the Domain layer (entities).
/// They contain business logic, validation, and orchestration.
/// </summary>
public interface IExampleService
{
    /// <summary>
    /// Example method demonstrating the service pattern.
    /// In a real application, replace this with actual business logic.
    /// </summary>
    Task<ResponseInfo<string>> ExampleMethodAsync(string input);
}
