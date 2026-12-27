using Krosoft.Extensions.Data.Abstractions.Interfaces;
using Krosoft.Extensions.Data.EntityFramework.Extensions;
using Krosoft.Extensions.Data.EntityFramework.InMemory.Extensions;
using Krosoft.Extensions.Data.EntityFramework.InMemory.Tests.Core;
using Krosoft.Extensions.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Krosoft.Extensions.Data.EntityFramework.InMemory.Tests.Extensions;

[TestClass]
public class ServiceCollectionExtensionsTests : BaseTest
{
    private ServiceProvider _serviceProvider = null!;

    protected override void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddRepositories();
        services.AddDbContextInMemory<TacheContext>(true);
    }

    [TestInitialize]
    public void SetUp()
    {
        _serviceProvider = CreateServiceCollection();
    }

    [TestCleanup]
    public async Task Cleanup() => await _serviceProvider.DisposeAsync();

    [TestMethod]
    public void AddDbContextInMemory_MemeScope_DbContextEtContexteConcretSontLaMemeInstance()
    {
        using var scope = _serviceProvider.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<DbContext>();
        var tacheContext = scope.ServiceProvider.GetRequiredService<TacheContext>();

        Check.That(dbContext).IsSameReferenceAs(tacheContext);
    }

    [TestMethod]
    public void AddDbContextInMemory_ScopesDifferents_InstancesDifferentes()
    {
        using var scope1 = _serviceProvider.CreateScope();
        using var scope2 = _serviceProvider.CreateScope();

        var dbContext1 = scope1.ServiceProvider.GetRequiredService<DbContext>();
        var dbContext2 = scope2.ServiceProvider.GetRequiredService<DbContext>();

        Check.That(dbContext1).Not.IsSameReferenceAs(dbContext2);
    }

    [TestMethod]
    public async Task SaveChangesAsync_EntiteAjouteeViaContexteConcret_EstSauvegardeeParLUnitOfWork()
    {
        using (var scope = _serviceProvider.CreateScope())
        {
            var tacheContext = scope.ServiceProvider.GetRequiredService<TacheContext>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            tacheContext.Taches.Add(new Tache { Libelle = "Relancer le client" });
            var nbEcritures = await unitOfWork.SaveChangesAsync(CancellationToken.None);

            Check.That(nbEcritures).IsEqualTo(1);
        }

        using (var scope = _serviceProvider.CreateScope())
        {
            var taches = await scope.ServiceProvider.GetRequiredService<TacheContext>()
                                    .Taches
                                    .ToListAsync(CancellationToken.None);

            Check.That(taches.Select(t => t.Libelle)).ContainsExactly("Relancer le client");
        }
    }

    [TestMethod]
    public void AddDbContextInMemory_Options_UtilisentLeLoggerFactoryDeLApplication()
    {
        using var serviceProvider = CreateServiceCollection();
        using var scope = serviceProvider.CreateScope();

        var options = scope.ServiceProvider.GetRequiredService<DbContextOptions<TacheContext>>();

        Check.That(options.GetExtension<CoreOptionsExtension>().LoggerFactory).IsNull();
    }
}
