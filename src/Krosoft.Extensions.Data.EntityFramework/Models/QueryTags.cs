namespace Krosoft.Extensions.Data.EntityFramework.Models;

/// <summary>
/// Tags de requête (<c>TagWith</c>) interprétés par les providers Krosoft.
/// </summary>
public static class QueryTags
{
    /// <summary>
    /// Demande un verrouillage <c>FOR UPDATE SKIP LOCKED</c> des lignes lues, si le provider le gère.
    /// </summary>
    public const string ForUpdateSkipLocked = "krosoft:for-update-skip-locked";
}
