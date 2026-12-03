using System.Data.Common;
using Krosoft.Extensions.Data.EntityFramework.Models;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Krosoft.Extensions.Data.EntityFramework.PostgreSql.Interceptors;

/// <summary>
/// Ajoute <c>FOR UPDATE SKIP LOCKED</c> aux requêtes taguées avec <see cref="QueryTags.ForUpdateSkipLocked" />.
/// </summary>
public sealed class ForUpdateSkipLockedInterceptor : DbCommandInterceptor
{
    private const string Clause = "FOR UPDATE SKIP LOCKED";
    private const string TagComment = "-- " + QueryTags.ForUpdateSkipLocked;

    public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command,
                                                                     CommandEventData eventData,
                                                                     InterceptionResult<DbDataReader> result)
    {
        ApplyLock(command);
        return result;
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
                                                                                     CommandEventData eventData,
                                                                                     InterceptionResult<DbDataReader> result,
                                                                                     CancellationToken cancellationToken = default)
    {
        ApplyLock(command);
        return ValueTask.FromResult(result);
    }

    private static void ApplyLock(DbCommand command)
    {
        var commandText = command.CommandText;
        if (!IsTagged(commandText))
        {
            return;
        }

        var body = commandText.TrimEnd();
        var hasSemicolon = body.EndsWith(';');
        if (hasSemicolon)
        {
            body = body[..^1].TrimEnd();
        }

        if (body.EndsWith(Clause, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        command.CommandText = $"{body}\n{Clause}{(hasSemicolon ? ";" : string.Empty)}";
    }

    private static bool IsTagged(string? commandText)
    {
        if (string.IsNullOrEmpty(commandText) || !commandText.Contains(TagComment, StringComparison.Ordinal))
        {
            return false;
        }

        foreach (var line in commandText.AsSpan().EnumerateLines())
        {
            if (line.Trim().SequenceEqual(TagComment))
            {
                return true;
            }
        }

        return false;
    }
}
