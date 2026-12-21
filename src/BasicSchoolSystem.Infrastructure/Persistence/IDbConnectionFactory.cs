using System.Data.Common;

namespace BasicSchoolSystem.Infrastructure.Persistence;

public interface IDbConnectionFactory
{
    /// <summary>Returns an open connection that the caller must dispose.</summary>
    Task<DbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default);
}
