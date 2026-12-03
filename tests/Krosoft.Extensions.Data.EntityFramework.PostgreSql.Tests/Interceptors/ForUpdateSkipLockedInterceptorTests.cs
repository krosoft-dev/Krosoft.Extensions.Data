using System.Data.Common;
using Krosoft.Extensions.Data.EntityFramework.Models;
using Krosoft.Extensions.Data.EntityFramework.PostgreSql.Interceptors;
using Krosoft.Extensions.Testing;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Krosoft.Extensions.Data.EntityFramework.PostgreSql.Tests.Interceptors;

[TestClass]
public class ForUpdateSkipLockedInterceptorTests : BaseTest
{
    private const string Requete = "SELECT t.\"Id\", t.\"Libelle\"\nFROM \"Taches\" AS t\nORDER BY t.\"CreeLe\"\nLIMIT @p";
    private static readonly string Tag = $"-- {QueryTags.ForUpdateSkipLocked}";

    private ForUpdateSkipLockedInterceptor _interceptor = null!;

    [TestInitialize]
    public void SetUp()
    {
        _interceptor = new ForUpdateSkipLockedInterceptor();
    }

    private static DbCommand CreateCommand(string commandText)
    {
        var command = new Mock<DbCommand>();
        command.SetupProperty(c => c.CommandText, commandText);
        return command.Object;
    }

    private string Executer(string commandText)
    {
        var command = CreateCommand(commandText);
        _interceptor.ReaderExecuting(command, null!, default);
        return command.CommandText;
    }

    [TestMethod]
    public void ReaderExecuting_CommandeTaguee_AjouteForUpdateSkipLocked()
    {
        var sql = Executer($"{Tag}\n\n{Requete}");

        Check.That(sql).IsEqualTo($"{Tag}\n\n{Requete}\nFOR UPDATE SKIP LOCKED");
    }

    [TestMethod]
    public void ReaderExecuting_CommandeTagueeAvecFinsDeLigneWindows_AjouteForUpdateSkipLocked()
    {
        var sql = Executer($"{Tag}\r\n\r\n{Requete}\r\n");

        Check.That(sql).IsEqualTo($"{Tag}\r\n\r\n{Requete}\nFOR UPDATE SKIP LOCKED");
    }

    [TestMethod]
    public void ReaderExecuting_CommandeTagueeParmiDAutresTags_AjouteForUpdateSkipLocked()
    {
        var sql = Executer($"-- Drainer outbox\n{Tag}\n\n{Requete}");

        Check.That(sql).EndsWith("LIMIT @p\nFOR UPDATE SKIP LOCKED");
    }

    [TestMethod]
    public void ReaderExecuting_CommandeNonTaguee_NeModifiePasLaCommande()
    {
        var sql = Executer(Requete);

        Check.That(sql).IsEqualTo(Requete);
    }

    [TestMethod]
    public void ReaderExecuting_TagDansUneValeurLitterale_NeModifiePasLaCommande()
    {
        var requete = $"SELECT * FROM \"Taches\" WHERE \"Libelle\" = '{Tag}'";

        var sql = Executer(requete);

        Check.That(sql).IsEqualTo(requete);
    }

    [TestMethod]
    public void ReaderExecuting_PointVirguleFinal_InsereLeVerrouAvantLePointVirgule()
    {
        var sql = Executer($"{Tag}\n\n{Requete};\n");

        Check.That(sql).IsEqualTo($"{Tag}\n\n{Requete}\nFOR UPDATE SKIP LOCKED;");
    }

    [TestMethod]
    public void ReaderExecuting_CommandeDejaVerrouillee_NAjoutePasLeVerrouDeuxFois()
    {
        var command = CreateCommand($"{Tag}\n\n{Requete};");

        _interceptor.ReaderExecuting(command, null!, default);
        _interceptor.ReaderExecuting(command, null!, default);

        Check.That(command.CommandText).IsEqualTo($"{Tag}\n\n{Requete}\nFOR UPDATE SKIP LOCKED;");
    }

    [TestMethod]
    public async Task ReaderExecutingAsync_CommandeTaguee_AjouteForUpdateSkipLocked()
    {
        var command = CreateCommand($"{Tag}\n\n{Requete}");

        await _interceptor.ReaderExecutingAsync(command, null!, default, CancellationToken.None);

        Check.That(command.CommandText).IsEqualTo($"{Tag}\n\n{Requete}\nFOR UPDATE SKIP LOCKED");
    }

    [TestMethod]
    public async Task ReaderExecutingAsync_CommandeNonTaguee_NeModifiePasLaCommande()
    {
        var command = CreateCommand(Requete);

        await _interceptor.ReaderExecutingAsync(command, null!, default, CancellationToken.None);

        Check.That(command.CommandText).IsEqualTo(Requete);
    }
}
