# Guia para agentes — `autenticacao-service` (FIAP X)

Serviço de autenticação do sistema FIAP X. Org [`fiap-x-vcosta`](https://github.com/fiap-x-vcosta).

## Antes de mudar código

1. Não inventar requisito fora do [`docs`](https://github.com/fiap-x-vcosta/docs) + decisões já publicadas na org.
2. **Git:** nunca commit/push direto em `main` — branch → PR → merge humano (ver [`.cursor/rules/git-workflow.mdc`](.cursor/rules/git-workflow.mdc)).
3. Naming: proibida a string que combina o produto com “videos” em camel/kebab/snake.
4. README autocontido na org — sem links para material fora do Git da org.
5. Canon de produto: [`fiap-x-vcosta/docs`](https://github.com/fiap-x-vcosta/docs).

## Layout

| Peça | Papel |
|------|--------|
| `src/Domain` | Entidade `Usuario` |
| `src/Application` | UseCases MediatR + ports |
| `src/Infrastructure` | EF Core, JwtIssuer, PasswordHasher |
| `src/Api` | Controllers `Business/` + `SystemApi/`, health, Swagger |
| `tests/UnitTests` | Unitários (gate Coverlet 80% line/branch por assembly) |
| `tests/IntegrationTests` | HTTP + Testcontainers Postgres |
| `docs/modelo-de-dados.md` | ER |
| `terraform/` | Cloud SQL + SM `autenticacao-service-app-config` |
| `.github/workflows/` | `ci-terraform`; `tf-apply` / `tf-destroy` manuais |
| `nuget.config` | `building-blocks` → GitHub Packages |

Dependências apontam para dentro. Sem comentários narrativos em C#. Sem seed EF. Sem HTTPRoute público neste serviço. Apply/destroy GCP só com confirmação humana.

## Comandos

```bash
dotnet restore autenticacao-service.sln
dotnet build autenticacao-service.sln -c Release
dotnet test tests/UnitTests/UnitTests.csproj -c Release \
  /p:CollectCoverage=true \
  /p:CoverletOutputFormat=cobertura \
  /p:Include=[Domain]*%2c[Application]*%2c[Infrastructure]*%2c[Api]* \
  /p:ExcludeByFile=**/Program.cs%2c**/ServiceCollectionExtensions.cs%2c**/WebApplicationExtensions.cs%2c**/AppDbContextFactory.cs%2c**/Migrations/**/*.cs \
  /p:Threshold=80 \
  /p:ThresholdType=line%2Cbranch \
  /p:ThresholdStat=minimum
dotnet test tests/IntegrationTests/IntegrationTests.csproj -c Release
```
