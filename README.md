# autenticacao-service

Serviço de autenticação do sistema FIAP X. Org [`fiap-x-vcosta`](https://github.com/fiap-x-vcosta).

Canon de produto: [`docs`](https://github.com/fiap-x-vcosta/docs).

## Escopo

- Conta com e-mail e senha (registro e login)
- Emissão de JWT **RS256** e publicação de **JWKS**
- Endpoint interno (`SystemApi`): e-mail por `userId` (consumo de `notificacao`)
- Persistência em **Cloud SQL** (Postgres)
- **Sem smoke próprio** — smoke de autenticação na orquestração e2e

## Layout

| Peça | Papel |
|------|--------|
| `src/Domain` | Domínio (entidades e regras) |
| `src/Application` | Casos de uso (MediatR) |
| `src/Infrastructure` | Persistência e integrações |
| `src/Api` | Host HTTP; controllers `Business/` e `SystemApi/` |
| `tests/UnitTests` | Testes unitários (gate 80%) |
| `tests/IntegrationTests` | Testes de integração (Testcontainers) |
| `terraform/` | Cloud SQL e IAM do serviço (quando existir) |
| `k8s/` | Manifests de deploy (quando existir) |

## Restore com `building-blocks`

Quando o `PackageReference` a `building-blocks` for adicionado, autentique o feed GitHub Packages da org (PAT com `read:packages`, sem commitar o token):

```bash
dotnet nuget add source https://nuget.pkg.github.com/fiap-x-vcosta/index.json \
  --name github \
  --username SEU_USUARIO_GITHUB \
  --password SEU_PAT \
  --store-password-in-clear-text
```

O `nuget.config` já mapeia o pacote `building-blocks` para o feed `github`.

## Comandos

```bash
dotnet restore autenticacao-service.sln
dotnet build autenticacao-service.sln -c Release
dotnet test autenticacao-service.sln -c Release
```
