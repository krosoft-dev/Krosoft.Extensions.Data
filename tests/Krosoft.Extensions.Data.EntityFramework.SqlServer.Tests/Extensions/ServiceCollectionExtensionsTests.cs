using Krosoft.Extensions.Data.EntityFramework.SqlServer.Extensions;
using Krosoft.Extensions.Data.EntityFramework.SqlServer.Tests.Core;
using Krosoft.Extensions.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Krosoft.Extensions.Data.EntityFramework.SqlServer.Tests.Extensions;

[TestClass]
public class ServiceCollectionExtensionsTests : BaseTest
{
    protected override void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContextSqlServer<TacheContext>("Server=localhost;Database=krosoft;Trusted_Connection=True;TrustServerCertificate=True");
    }

    [TestMethod]
    public void AddDbContextSqlServer_MemeScope_DbContextEtContexteConcretSontLaMemeInstance()
    {
        using var serviceProvider = CreateServiceCollection();
        using var scope = serviceProvider.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<DbContext>();
        var tacheContext = scope.ServiceProvider.GetRequiredService<TacheContext>();

        Check.That(dbContext).IsSameReferenceAs(tacheContext);
    }
}
