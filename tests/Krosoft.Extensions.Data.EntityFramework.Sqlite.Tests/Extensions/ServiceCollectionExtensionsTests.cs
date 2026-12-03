using Krosoft.Extensions.Data.EntityFramework.Sqlite.Extensions;
using Krosoft.Extensions.Data.EntityFramework.Sqlite.Tests.Core;
using Krosoft.Extensions.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Krosoft.Extensions.Data.EntityFramework.Sqlite.Tests.Extensions;

[TestClass]
public class ServiceCollectionExtensionsTests : BaseTest
{
    protected override void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContextSqlite<TacheContext>("Data Source=:memory:");
    }

    [TestMethod]
    public void AddDbContextSqlite_MemeScope_DbContextEtContexteConcretSontLaMemeInstance()
    {
        using var serviceProvider = CreateServiceCollection();
        using var scope = serviceProvider.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<DbContext>();
        var tacheContext = scope.ServiceProvider.GetRequiredService<TacheContext>();

        Check.That(dbContext).IsSameReferenceAs(tacheContext);
    }
}
