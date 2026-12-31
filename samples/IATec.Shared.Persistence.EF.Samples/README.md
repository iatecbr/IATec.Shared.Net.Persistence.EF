# IATec.Shared.Persistence.EF.Samples

Exemplo executável das extensões de consulta da library `IATec.Shared.EF.Repository`.

## Métodos demonstrados

| API | Uso |
|---|---|
| `QueryableExtension.Ordering` | Ordena a consulta no banco antes da paginação; `IsActive` é prioridade descendente e `Name` é a ordenação solicitada |
| `PagePaginate.PaginateAsync` sem selector | Retorna entidades paginadas com `CountAsync` e `ToListAsync` |
| `PagePaginate.PaginateAsync` com selector | Projeta somente o DTO necessário e pagina o resultado |

## Boas práticas demonstradas

- `AsNoTracking()` em consultas somente de leitura.
- Ordenação aplicada antes de `PaginateAsync`, para que as páginas sejam determinísticas.
- Projeção com expressão, evitando materializar colunas que o DTO não usa.
- `page` base zero e `limit` explícito.
- `CancellationToken` encaminhado para a consulta.
- O sample usa o provider InMemory apenas para executar sem infraestrutura; os testes de integração oficiais usam PostgreSQL e MySQL reais.

Execute com:

```bash
dotnet run --project samples/IATec.Shared.Persistence.EF.Samples
```
