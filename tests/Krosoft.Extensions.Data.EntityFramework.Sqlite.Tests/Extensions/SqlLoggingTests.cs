using Krosoft.Extensions.Data.EntityFramework.Sqlite.Extensions;
using Krosoft.Extensions.Data.EntityFramework.Sqlite.Tests.Core;
using Krosoft.Extensions.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Krosoft.Extensions.Data.EntityFramework.Sqlite.Tests.Extensions;

[TestClass]
public class SqlLoggingTests : BaseTest
{
    private readonly LogCollectorProvider _logCollector = new();

    protected override void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContextSqlite<TacheContext>("Data Source=:memory:");
    }

    [TestMethod]
    public void AddDbContextSqlite_CategorieSqlEnInformation_LogueLaRequete()
    {
        using var serviceProvider = CreateServiceProvider(LogLevel.Information);
        using var scope = serviceProvider.CreateScope();

        scope.ServiceProvider.GetRequiredService<TacheContext>().Database.ExecuteSqlRaw("SELECT 42");

        Check.That(_logCollector.Logs.Any(l => l.Level == LogLevel.Information && l.Message.Contains("SELECT 42"))).IsTrue();
    }

    [TestMethod]
    public void AddDbContextSqlite_CategorieSqlEnWarning_NeLoguePasLaRequete()
    {
        using var serviceProvider = CreateServiceProvider(LogLevel.Warning);
        using var scope = serviceProvider.CreateScope();

        scope.ServiceProvider.GetRequiredService<TacheContext>().Database.ExecuteSqlRaw("SELECT 42");

        Check.That(_logCollector.Logs).IsEmpty();
    }

    [TestMethod]
    public void AddDbContextSqlite_RequeteEnEchec_LogueLErreur()
    {
        using var serviceProvider = CreateServiceProvider(LogLevel.Warning);
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TacheContext>();

        Check.ThatCode(() => context.Database.ExecuteSqlRaw("SELECT * FROM table_inexistante")).Throws<SqliteException>();

        Check.That(_logCollector.Logs.Any(l => l.Level == LogLevel.Error && l.Message.Contains("table_inexistante"))).IsTrue();
    }

    private ServiceProvider CreateServiceProvider(LogLevel sqlLogLevel) =>
        CreateServiceCollection(services => services.AddLogging(builder => builder.AddProvider(_logCollector)
                                                                                  .SetMinimumLevel(LogLevel.Warning)
                                                                                  .AddFilter(DbLoggerCategory.Database.Command.Name, sqlLogLevel)));
}
