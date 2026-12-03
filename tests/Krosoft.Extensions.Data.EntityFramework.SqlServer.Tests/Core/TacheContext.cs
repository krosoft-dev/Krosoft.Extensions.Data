using Microsoft.EntityFrameworkCore;

namespace Krosoft.Extensions.Data.EntityFramework.SqlServer.Tests.Core;

public class TacheContext(DbContextOptions<TacheContext> options) : DbContext(options)
{
    public DbSet<Tache> Taches => Set<Tache>();
}
