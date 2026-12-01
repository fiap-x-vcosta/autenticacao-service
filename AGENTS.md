# Guia para agentes — `autenticacao-service` (FIAP X)

Microsserviço de autenticação do sistema FIAP X. Org [`fiap-x-vcosta`](https://github.com/fiap-x-vcosta).

## Antes de mudar código

1. Não inventar requisito fora do canon [`docs`](https://github.com/fiap-x-vcosta/docs) e decisões já publicadas neste repo.
2. Se domínio, JWT/JWKS, contratos HTTP ou Cloud SQL estiverem ambíguos, **perguntar** antes de endurecer.
3. **Git:** nunca commit/push direto em `main` — branch → PR → merge humano (ver [`.cursor/rules/git-workflow.mdc`](.cursor/rules/git-workflow.mdc)).
4. Naming: proibida a string que combina o produto com “videos” em camel/kebab/snake. Preferir `fiap-x`, `processamento`, `midia`, `frames`.
5. README autocontido na org — sem links para material fora do Git da org.
6. Controllers por audiência: `Business/` (usuário) e `SystemApi/` (serviço a serviço). Namespace do interno: `SystemApi`, não `System`.
7. Sem smoke próprio neste repo — smoke via e2e.

## Layout

| Peça | Papel |
|------|--------|
| `src/Domain` | Domínio |
| `src/Application` | Casos de uso (MediatR) |
| `src/Infrastructure` | Persistência e integrações |
| `src/Api` | Host HTTP |
| `tests/UnitTests` | Unitários + Coverlet 80 |
| `tests/IntegrationTests` | Integração (Testcontainers) |
| `terraform/` | Cloud SQL / IAM do serviço |
| `k8s/` | Manifests |

Dependências de pacote com versão exata. Sem comentários narrativos em C#.

## Fora de escopo

Código de outros microsserviços, orquestração e2e/smoke GCP, Terraform de bootstrap/cluster/tópicos compartilhados.

## Comandos

```bash
dotnet restore autenticacao-service.sln
dotnet build autenticacao-service.sln -c Release
dotnet test autenticacao-service.sln -c Release
```
