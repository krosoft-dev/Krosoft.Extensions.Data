using Krosoft.Extensions.Data.EntityFramework.Extensions;
using Krosoft.Extensions.Data.EntityFramework.Models;
using Krosoft.Extensions.Data.EntityFramework.PostgreSql.Extensions;
using Krosoft.Extensions.Data.EntityFramework.PostgreSql.Interceptors;
using Krosoft.Extensions.Data.EntityFramework.PostgreSql.Tests.Core;
using Krosoft.Extensions.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Krosoft.Extensions.Data.EntityFramework.PostgreSql.Tests.Extensions;

[TestClass]
public class QueryableExtensionsTests : BaseTest
{
    private ServiceProvider _serviceProvider = null!;

    protected override void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContextPostgreSql<TacheContext>("Host=localhost;Database=krosoft_tests");
    }

    [TestInitialize]
    public void SetUp()
    {
        _serviceProvider = CreateServiceCollection();
    }

    [TestCleanup]
    public void TearDown()
    {
        _serviceProvider.Dispose();
    }

    private TacheContext GetContext() => _serviceProvider.CreateScope().ServiceProvider.GetRequiredService<TacheContext>();

    [TestMethod]
    public void ForUpdateSkipLocked_RequeteTaguee_GenereLeCommentaireDeVerrou()
    {
        var sql = GetContext().Taches
                              .Where(t => t.Libelle == "a traiter")
                              .ForUpdateSkipLocked()
                              .ToQueryString();

        Check.That(sql).Contains($"-- {QueryTags.ForUpdateSkipLocked}");
    }

    [TestMethod]
    public void ForUpdateSkipLocked_RequeteNonTaguee_NeGenerePasLeCommentaireDeVerrou()
    {
        var sql = GetContext().Taches
                              .Where(t => t.Libelle == "a traiter")
                              .ToQueryString();

        Check.That(sql).Not.Contains(QueryTags.ForUpdateSkipLocked);
    }

    [TestMethod]
    public void AddDbContextPostgreSql_EnregistreLIntercepteurDeVerrou()
    {
        var interceptors = GetContext().GetService<IDbContextOptions>()
                                       .FindExtension<CoreOptionsExtension>()!
                                       .Interceptors!;

        Check.That(interceptors.OfType<ForUpdateSkipLockedInterceptor>()).HasSize(1);
    }
}
