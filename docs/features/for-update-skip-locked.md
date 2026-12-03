# Verrouillage FOR UPDATE SKIP LOCKED

Prise de lignes en bail sans que deux consommateurs (réplicas, workers) lisent les mêmes : chaque transaction verrouille les lignes qu'elle lit et ignore celles déjà verrouillées par une autre.

## Usage

`ForUpdateSkipLocked()` (`Krosoft.Extensions.Data.EntityFramework.Extensions`) tague la requête avec `QueryTags.ForUpdateSkipLocked` (`krosoft:for-update-skip-locked`) :

```csharp
await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

var messages = await context.Set<Message>()
                            .Where(m => m.TraiteLe == null)
                            .OrderBy(m => m.CreeLe)
                            .Take(50)
                            .ForUpdateSkipLocked()
                            .ToListAsync(cancellationToken);

// traitement + mise à jour des lignes

await context.SaveChangesAsync(cancellationToken);
await transaction.CommitAsync(cancellationToken);
```

## Providers

| Provider | Comportement |
|---|---|
| PostgreSQL | `ForUpdateSkipLockedInterceptor`, enregistré automatiquement par `AddDbContextPostgreSql`, ajoute `FOR UPDATE SKIP LOCKED` en fin de requête (avant un éventuel `;` final). |
| InMemory, Sqlite, SqlServer | No-op : la requête est exécutée sans verrou. |

## Limites

- Requête sur une seule table : pas d'`Include`, de jointure, de `DISTINCT` ni de `GROUP BY`.
- Le verrou n'a d'effet que dans une transaction explicite ; sans elle, il est relâché dès la fin de la requête.
- `Take` reste compatible : `... LIMIT n FOR UPDATE SKIP LOCKED` est valide en PostgreSQL.
