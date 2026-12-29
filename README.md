# ProjetoAcademia — API

Backend do Projeto Academia: API que guarda as fichas de treino, as sessões executadas série a
série, o cardio e o histórico de peso de cada usuário. Cada usuário só enxerga os próprios dados.

Arquitetura, modelo de dados e convenções estão no
[`Planejamento.md`](https://github.com/Zanatta97/ProjetoAcademia/blob/main/Planejamento.md) do repo
pai.

## Stack

- .NET 11, ASP.NET Core com controllers
- EF Core + SQL Server (Azure SQL Database em produção), tabelas e colunas em snake_case
- ASP.NET Core Identity com bearer token e refresh
- FluentValidation; mapeamento manual por extensões `ToResponse()`
- OpenAPI nativo + Scalar
- xUnit, `WebApplicationFactory` e LocalDB nos testes (os de integração só rodam no Windows)

## Estrutura

Clean Architecture com um projeto por camada: `Domain` → `Application` → `Infra` → `Api`.

## Como rodar

> A preencher conforme o projeto crescer (pré-requisitos, connection string, migrations, porta).
