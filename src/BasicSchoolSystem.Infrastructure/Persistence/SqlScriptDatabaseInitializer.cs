using System.Reflection;
using BasicSchoolSystem.Application.Abstractions;
using Dapper;

namespace BasicSchoolSystem.Infrastructure.Persistence;

/// <summary>
/// Runs the embedded <c>Persistence/Scripts/*.sql</c> files in file-name order inside one transaction.
/// Every script is idempotent, so this runs safely on every startup.
/// </summary>
public sealed class SqlScriptDatabaseInitializer(IDbConnectionFactory connectionFactory) : IDatabaseInitializer
{
    private const string ScriptsResourcePrefix = "BasicSchoolSystem.Infrastructure.Persistence.Scripts.";
    private const string ScriptExtension = ".sql";

    private static readonly Assembly ScriptsAssembly = typeof(SqlScriptDatabaseInitializer).Assembly;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var scriptResourceNames = ScriptsAssembly
            .GetManifestResourceNames()
            .Where(name => name.StartsWith(ScriptsResourcePrefix, StringComparison.Ordinal)
                && name.EndsWith(ScriptExtension, StringComparison.Ordinal))
            .Order(StringComparer.Ordinal)
            .ToList();

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        foreach (var scriptResourceName in scriptResourceNames)
        {
            var script = await ReadScriptAsync(scriptResourceName, cancellationToken);
            await connection.ExecuteAsync(
                new CommandDefinition(script, transaction: transaction, cancellationToken: cancellationToken));
        }

        await transaction.CommitAsync(cancellationToken);
    }

    private static async Task<string> ReadScriptAsync(string resourceName, CancellationToken cancellationToken)
    {
        await using var stream = ScriptsAssembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded script '{resourceName}' was not found.");
        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync(cancellationToken);
    }
}
