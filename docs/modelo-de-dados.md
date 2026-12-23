# Modelo de dados — `autenticacao-service`

Persistência: PostgreSQL (Cloud SQL na GCP; Postgres local nos testes).

## Usuario

| Coluna | Tipo | Regras |
|--------|------|--------|
| `Id` | `uuid` | PK; vira claim `sub` do JWT |
| `Email` | `text` | único; normalizado em minúsculas; identificador de login |
| `SenhaHash` | `text` | hash PBKDF2 (`PasswordHasher`) |
| `Role` | `character varying(16)` | `user` ou `admin`; cadastro público nasce `user`; seed promove/cria `admin` |
| `CriadoEm` | `timestamptz` | UTC no cadastro |

Índice único em `Email`.
