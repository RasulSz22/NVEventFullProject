using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NVProjectLab.Application.Exceptions;
using NVProjectLab.Application.Interfaces.Services;

namespace NVProjectLab.Infrastructure.Data;

public class TransactionService : ITransactionService
{
    private readonly AppDbContext _context;

    public TransactionService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<T> ExecuteAsync<T>(Func<Task<T>> operation)
    {
        try
        {
            await using var transaction = await _context.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            var result = await operation();

            await transaction.CommitAsync();

            return result;
        }
        catch (Exception ex) when (
            ex.GetBaseException() is SqlException { Number: 1205 })
        {
            throw new BusinessException(
                "Concurrent update. Please retry the request."
            );
        }
    }
}