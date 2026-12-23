# autenticacao-service

Serviço de autenticação do sistema FIAP X. Org [`fiap-x-vcosta`](https://github.com/fiap-x-vcosta).

Canon de produto: [`docs`](https://github.com/fiap-x-vcosta/docs).

## Escopo

- Conta com e-mail e senha (registro e login)
- Emissão de JWT **RS256** e publicação de **JWKS**
- Endpoint interno (`SystemApi`): e-mail por `userId` (consumo de `notificacao`) e listagem paginada de usuários
- Seed do primeiro administrador (`SeedAdmin`) quando `SeedAdmin:Senha` está definida (`admin@teste.com`)
- No registro e no seed, cria a assinatura no plano `minimo` via SystemApi do `assinatura`; falha responde **503** (no registro, remove o usuário recém-criado). O compose do `assinatura` precisa estar no ar (`:8088`) antes do registro/seed
- Persistência em **PostgreSQL** / Cloud SQL
- **Sem smoke próprio** — smoke de autenticação na orquestração e2e

## Endpoints

| Método | Path | Auth |
|--------|------|------|
| `POST` | `/autenticacao/registro` | anônimo → `{ "token": "…" }`; **503** se `assinatura` indisponível |
| `POST` | `/autenticacao/login` | anônimo → `{ "token": "…" }` |
| `GET` | `/autenticacao/.well-known/jwks.json` | anônimo |
| `GET` | `/autenticacao/health` | anônimo |
| `GET` | `/system/autenticacao/usuarios/{userId}/email` | `X-Service-Key` |
| `GET` | `/system/autenticacao/usuarios?limit&cursor&email` | `X-Service-Key` |

## JWT

| Campo | Valor |
|-------|--------|
| `iss` | `autenticacao-service` |
| `aud` | `fiap-x` |
| `sub` | `userId` (UUID) |
| `role` | `user` ou `admin` |
| TTL | 60 minutos |
| Alg | RS256 |

Chave privada: `Jwt:SigningKeyPem` (PEM). Em Development/Testing, se existir `.local/jwt/private.pem`, o host carrega automaticamente.

## Layout

| Peça | Papel |
|------|--------|
| `src/Domain` | Entidade `Usuario` e exceções |
| `src/Application` | Casos de uso MediatR |
| `src/Infrastructure` | EF Core, JWT issuer, PasswordHasher |
| `src/Api` | Controllers `Business/` e `SystemApi/` |
| `docs/modelo-de-dados.md` | ER do serviço |
| `tests/UnitTests` | Gate Coverlet ≥ 80% line/branch |
| `tests/IntegrationTests` | HTTP + Testcontainers Postgres |
| `terraform/` | Cloud SQL (`db-f1-micro`) + Secret Manager app-config |
| `k8s/` | Deployment (SQL proxy + Datadog), Service ClusterIP, HPA, KSA — **sem** HTTPRoute público |
| `Dockerfile` | Multi-stage .NET 8 + secret NuGet BuildKit |
| `docker-compose.yml` | Postgres 16 + API (profile `app`) |
| `scripts/setup-local-jwt.sh` | Par RSA de teste → `.local/jwt/` + `JWT_SIGNING_KEY_PEM` no `.env` |
| `docs/requestly/` | Collection Requestly (envs em `e2e`) |
| `.github/workflows/` | CI dotnet+terraform no PR; SonarCloud também no `push` da `main`; `build-push`; `deploy` / `tf-apply` / `tf-destroy` manuais |

## Local

```bash
cp .env.example .env
export NUGET_AUTH_TOKEN=…          # PAT read:packages (docker build)
./scripts/setup-local-jwt.sh       # .local/jwt + JWT_SIGNING_KEY_PEM no .env
# Preencha SEED_ADMIN_SENHA / SeedAdmin__Senha no .env para criar admin@teste.com

# Compose do assinatura-service (porta 8088) antes do registro/seed
# no repositório assinatura-service: docker compose --profile app up --build

# Só o Postgres (dotnet run no host)
docker compose up db -d
dotnet run --project src/Api/Api.csproj
# → http://localhost:8080/autenticacao/health
# Swagger: http://localhost:8080/swagger

# API + Postgres no Compose (porta 8081)
docker compose --profile app up --build
# → http://localhost:8081/autenticacao/health
# Swagger: http://localhost:8081/swagger
```

Em Development/Testing, se existir `.local/jwt/private.pem`, o host carrega a chave automaticamente. No Compose a API usa `JWT_SIGNING_KEY_PEM`, `SEED_ADMIN_SENHA` e `ASSINATURA_BASE_URL` do `.env`.

Requestly: collection em [`docs/requestly/`](docs/requestly/) (`authBaseUrl`). Environments compartilhados: [`e2e/docs/requestly/environments/fiap-x.requestly.json`](https://github.com/fiap-x-vcosta/e2e/blob/main/docs/requestly/environments/fiap-x.requestly.json). Sem rota pública na GCP — smoke canônico via e2e.

## Kubernetes

- Namespace `fiap-x`; Service ClusterIP; Workload Identity KSA→GSA `autenticacao-service@fiap-x-vcosta.iam.gserviceaccount.com`
- Sidecars: Cloud SQL Auth Proxy (privado) + Datadog agent
- **Sem** `HTTPRoute` / `HealthCheckPolicy` — API só interna ao cluster (RNF04; entrada pública = `/bff`)
- Deploy manual (`workflow_dispatch`) sincroniza Secret a partir de org secrets + SM `autenticacao-service-app-config` (`SeedAdmin__Senha` incluso)
- ConfigMap: `SeedAdmin__Email`, `Assinatura__BaseUrl` (`http://assinatura-service.fiap-x.svc.cluster.local`)
- Deploy usa `smoke_mode: in-cluster` (health ClusterIP). Orquestração canônica da janela = e2e `demo-up` / `demo-down`

## Infra GCP (Terraform)

- Instância Cloud SQL Postgres 16 privada (`db-f1-micro`, ZONAL, backups off)
- Database/usuário `autenticacao`
- Secret Manager `autenticacao-service-app-config` (JSON):
  - `ConnectionStrings__DefaultConnection` (`Host=127.0.0.1` via Cloud SQL Auth Proxy)
  - `Jwt__SigningKeyPem` (RSA 2048 gerada no TF)
  - `SeedAdmin__Senha` (gerada no TF; o deploy copia para o Secret do cluster)
- Apply/destroy: workflows manuais `tf-apply` / `tf-destroy` (custo; destruir após validar)
- Deploy GKE + smoke canônico: orquestração e2e

```bash
cd terraform
terraform fmt -check
terraform init -backend=false
terraform validate
```

## Config local

A connection string, a chave JWT e a senha do seed **não** ficam em `appsettings.json` (evita credencial hardcoded). Use `.env` / variáveis de ambiente:

- `ConnectionStrings__DefaultConnection` (Compose `db` + `dotnet run`, ou design-time EF)
- `Jwt:SigningKeyPem` via `./scripts/setup-local-jwt.sh` → `.local/jwt/private.pem` (Development)
- `SeedAdmin__Senha` / `SEED_ADMIN_SENHA` (vazio = não faz seed)
- `Assinatura__BaseUrl` / `ASSINATURA_BASE_URL`

## Restore com `building-blocks`

Autentique o feed GitHub Packages da org (PAT com `read:packages`, sem commitar o token):

```bash
dotnet nuget add source https://nuget.pkg.github.com/fiap-x-vcosta/index.json \
  --name github \
  --username SEU_USUARIO_GITHUB \
  --password SEU_PAT \
  --store-password-in-clear-text
```

O `nuget.config` mapeia o pacote `building-blocks` para o feed `github`.

## Comandos

```bash
dotnet restore autenticacao-service.sln
dotnet build autenticacao-service.sln -c Release
dotnet test tests/UnitTests/UnitTests.csproj -c Release \
  /p:CollectCoverage=true \
  /p:CoverletOutputFormat=cobertura \
  /p:Include=[Domain]*%2c[Application]*%2c[Infrastructure]*%2c[Api]* \
  /p:ExcludeByFile=**/Program.cs%2c**/ServiceCollectionExtensions.cs%2c**/WebApplicationExtensions.cs%2c**/Migrations/**/*.cs \
  /p:Threshold=80 \
  /p:ThresholdType=line%2Cbranch \
  /p:ThresholdStat=minimum
dotnet test tests/IntegrationTests/IntegrationTests.csproj -c Release
```
