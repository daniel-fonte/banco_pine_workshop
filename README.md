# Basic School System

Aplicação de console em .NET 10 com SQLite (Dapper), organizada em camadas.

## Estrutura

| Projeto | Responsabilidade | Depende de |
| --- | --- | --- |
| `src/BasicSchoolSystem.Domain` | Entidades, objetos de valor, exceções e contratos de repositório | — |
| `src/BasicSchoolSystem.Application` | Casos de uso, DTOs e abstrações de serviços externos | Domain |
| `src/BasicSchoolSystem.Infrastructure` | Fábrica de conexões SQLite, scripts SQL e repositórios com Dapper | Application |
| `src/BasicSchoolSystem.ConsoleApp` | Ponto de entrada, injeção de dependência, menus e telas | Application, Infrastructure |
| `tests/*` | Um projeto de testes (NUnit + Moq) para Domain, Application e Infrastructure | Camada testada |

As versões dos pacotes ficam em `Directory.Packages.props` e as configurações
comuns de compilação em `Directory.Build.props`.

## Comandos

```bash
dotnet tool restore
dotnet build BasicSchoolSystem.slnx
dotnet test BasicSchoolSystem.slnx
dotnet run --project src/BasicSchoolSystem.ConsoleApp
```

Testes de mutação com Stryker.NET (ferramenta local em `.config/dotnet-tools.json`):

```bash
dotnet stryker --solution BasicSchoolSystem.slnx --reporter html --reporter progress
```

O relatório HTML fica em `StrykerOutput/<data-hora>/reports/`.

## Banco de dados

Os repositórios obtêm conexões por `IDbConnectionFactory`. Os scripts SQL de criação
do esquema ficam em `src/BasicSchoolSystem.Infrastructure/Persistence/Scripts`; ainda
não há um mecanismo que os execute.
