using Krosoft.Extensions.Data.EntityFramework.PostgreSql.Extensions;
using Krosoft.Extensions.Data.EntityFramework.PostgreSql.Tests.Core;
using Krosoft.Extensions.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Krosoft.Extensions.Data.EntityFramework.PostgreSql.Tests.Extensions;

[TestClass]
public class ServiceCollectionExtensionsTests : BaseTest
{
    protected override void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContextPostgreSql<TacheContext>("Host=localhost;Database=krosoft;Username=krosoft;Password=krosoft");
    }

    [TestMethod]
    public void AddDbContextPostgreSql_MemeScope_DbContextEtContexteConcretSontLaMemeInstance()
    {
        using var serviceProvider = CreateServiceCollection();
        using var scope = serviceProvider.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<DbContext>();
        var tacheContext = scope.ServiceProvider.GetRequiredService<TacheContext>();

        Check.That(dbContext).IsSameReferenceAs(tacheContext);
    }

    [TestMethod]
    public void AddDbContextPostgreSql_Options_UtilisentLeLoggerFactoryDeLApplication()
    {
        using var serviceProvider = CreateServiceCollection();
        using var scope = serviceProvider.CreateScope();

        var options = scope.ServiceProvider.GetRequiredService<DbContextOptions<TacheContext>>();

        Check.That(options.GetExtension<CoreOptionsExtension>().LoggerFactory).IsNull();
    }
}
