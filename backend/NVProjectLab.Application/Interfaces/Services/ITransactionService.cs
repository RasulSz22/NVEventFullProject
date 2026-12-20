namespace NVProjectLab.Application.Interfaces.Services;

public interface ITransactionService
{
    Task<T> ExecuteAsync<T>(Func<Task<T>> operation);
}