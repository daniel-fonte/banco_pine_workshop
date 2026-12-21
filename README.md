# Basic School System

Aplicação de console em .NET 10 com SQLite (Dapper), organizada em camadas.

## Estrutura

| Projeto | Responsabilidade | Depende de |
| --- | --- | --- |
| `src/BasicSchoolSystem.Domain` | Entidades, objetos de valor, exceções e contratos de repositório | — |
| `src/BasicSchoolSystem.Application` | Casos de uso, DTOs e abstrações de serviços externos | Domain |
| `src/BasicSchoolSystem.Infrastructure` | Fábrica de conexões SQLite, scripts SQL e repositórios com Dapper | Application |
| `src/BasicSchoolSystem.ConsoleApp` | Ponto de entrada, injeção de dependência, menus e telas | Application, Infrastructure |
| `tests/*` | Um projeto de testes (xUnit) para Domain, Application e Infrastructure | Camada testada |

As versões dos pacotes ficam em `Directory.Packages.props` e as configurações
comuns de compilação em `Directory.Build.props`.

## Comandos

```bash
dotnet build
dotnet test
dotnet run --project src/BasicSchoolSystem.ConsoleApp
```

## Banco de dados

Os repositórios obtêm conexões por `IDbConnectionFactory`. Os scripts SQL de criação
do esquema ficam em `src/BasicSchoolSystem.Infrastructure/Persistence/Scripts`; ainda
não há um mecanismo que os execute.
