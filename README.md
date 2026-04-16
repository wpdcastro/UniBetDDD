# 🎰 UniBet API

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-blueviolet?style=for-the-badge&logo=dotnet" />
  <img src="https://img.shields.io/badge/C%23-Developer-239120?style=for-the-badge&logo=csharp" />
  <img src="https://img.shields.io/badge/MySQL-Database-4479A1?style=for-the-badge&logo=mysql&logoColor=white" />
  <img src="https://img.shields.io/badge/EF%20Core-Migrations-success?style=for-the-badge" />
  <img src="https://img.shields.io/badge/Swagger-API%20Docs-brightgreen?style=for-the-badge&logo=swagger" />
  <img src="https://img.shields.io/badge/xUnit-Testes-blueviolet?style=for-the-badge" />
  <img src="https://img.shields.io/badge/Status-Didático%20%2F%20Acadêmico-yellow?style=for-the-badge" />
</p>

API REST desenvolvida em **.NET 10** como projeto **didático** da disciplina  
**Arquitetura de Software e Desenvolvimento Fullstack**.

O objetivo **não** é entregar um sistema de apostas comercial, mas sim demonstrar:

- Separação de domínio em **Bounded Contexts** (Usuários e Jogos)
- Aplicação de **DDD** com Entities, Value Objects e regras de negócio no domínio
- Arquitetura limpa com **Use Cases** por operação
- Versionamento de banco com **EF Core Migrations**
- Testes unitários com **xUnit + Moq**

Este repositório serve como **exemplo estruturado** para fins educacionais e portfólio.

---

## 🧱 Tecnologias Utilizadas

- **.NET 10**
- **ASP.NET Core Web API**
- **Entity Framework Core 9** com **Pomelo** (MySQL)
- **Swashbuckle** (Swagger UI)
- **xUnit + Moq** para testes unitários
- Injeção de Dependência nativa do ASP.NET

---

## 📂 Estrutura do Projeto

```
UniBet/
├── Controllers/
│   ├── Users/
│   │   └── UserController.cs
│   └── Games/
│       └── GameController.cs
│
├── Entities/
│   ├── EntityBase.cs              ← Id, CreatedAt, RemovedAt
│   ├── Users/
│   │   └── User.cs
│   └── Games/
│       ├── Game.cs
│       └── Bet.cs
│
├── ValueObjects/
│   ├── Amount.cs                  ← valor > 0
│   ├── Email.cs                   ← formato com @
│   └── Team.cs                    ← nome não vazio
│
├── UseCases/
│   ├── Users/
│   │   ├── ChangeProfileUseCase.cs
│   │   └── UpdatePasswordUseCase.cs
│   └── Games/
│       ├── CreateGameUseCase.cs
│       ├── ListGamesUseCase.cs
│       ├── UpdateGameUseCase.cs
│       ├── DeleteGameUseCase.cs
│       ├── ActivateGameUseCase.cs
│       ├── CancelGameUseCase.cs
│       ├── FinishGameUseCase.cs
│       └── PlaceGameUseCase.cs
│
├── Repositories/
│   ├── Users/UserRepository.cs
│   └── Games/GameRepository.cs
│
├── Interfaces/
│   ├── IRepositories/
│   │   ├── Users/IUserRepository.cs
│   │   └── Games/IGameRepository.cs
│   └── IServices/
│       └── Users/IUserService.cs
│
├── Services/
│   └── Users/UserService.cs
│
├── DTOs/
│   ├── Users/
│   │   ├── CreateUserDTO.cs
│   │   ├── ChangeProfileDTO.cs
│   │   ├── UpdatePasswordDTO.cs
│   │   ├── UserEmail.cs
│   │   └── Filters/
│   │       ├── UserFilter.cs
│   │       └── PaginatorFilter.cs
│   └── Games/
│       ├── CreateGameDTO.cs
│       ├── UpdateGameDTO.cs
│       └── Requests/
│           └── PlaceGameRequest.cs
│
├── Data/
│   ├── Context.cs                 ← DbContext + mapeamento dos VOs
│   └── Seed.cs                    ← dados iniciais para dev
│
├── Helpers/
│   └── Paginator.cs
│
├── Migrations/
│
└── UniBet.Tests/
    ├── ValueObjects/
    │   ├── AmountTests.cs
    │   ├── EmailTests.cs
    │   └── TeamTests.cs
    ├── Entities/
    │   ├── UserTests.cs
    │   └── GameTests.cs
    └── UseCases/
        ├── Users/
        │   ├── ChangeProfileUseCaseTests.cs
        │   └── UpdatePasswordUseCaseTests.cs
        └── Games/
            ├── PlaceGameUseCaseTests.cs
            └── GameStatusUseCaseTests.cs
```

---

## 🔍 Sobre a Arquitetura

### Bounded Contexts

O domínio é dividido em dois contextos que se refletem em todas as camadas:

| Contexto | Responsabilidade |
|----------|-----------------|
| **Users** | Cadastro, perfil, senha e saldo |
| **Games** | Criação de jogos, ciclo de status e apostas |

### Entities

Herdam de `EntityBase` (`Id`, `CreatedAt`, `RemovedAt`). Toda regra de negócio vive aqui:

- `User.Withdraw(amount)` — valida saldo antes de debitar
- `User.UpdatePassword(pwd)` — valida presença de `*` e letra maiúscula
- `Game.Activate() / Finish() / Cancel()` — ciclo de vida com transições protegidas
- `Game.Place(userId, amount, team)` — só aceita aposta em jogo `Active`

### Value Objects

Imutáveis, com validação na construção:

| VO | Regra |
|----|-------|
| `Amount` | `value > 0` |
| `Email` | não vazio + contém `@` |
| `Team` | não vazio/whitespace |

### Use Cases

Uma classe por operação de negócio. Responsáveis por orquestrar repositórios e chamar métodos do domínio. Sem lógica própria — o domínio decide.

### Persistência de Value Objects

EF Core não serializa VOs diretamente. O padrão adotado expõe uma propriedade primitiva (`EmailValue`, `AmountValue`, `TeamValue`) mapeada para coluna, enquanto o VO fica marcado com `.Ignore()` no `Context`.

### Soft Delete

Nenhuma entidade é deletada fisicamente. O campo `RemovedAt` marca a exclusão lógica. Todos os queries filtram `WHERE RemovedAt IS NULL`.

---

## 🌐 Endpoints

### Usuários

| Método | Rota | Operação |
|--------|------|----------|
| `GET` | `/User` | Listar todos |
| `GET` | `/User/{id}` | Buscar por id |
| `POST` | `/User` | Criar usuário |
| `PUT` | `/User/{id}/profile` | Alterar nome e e-mail |
| `PATCH` | `/User/{id}/password` | Alterar senha |
| `DELETE` | `/User/{id}` | Soft delete |
| `POST` | `/User/Paginate` | Listagem paginada |

### Jogos

| Método | Rota | Operação |
|--------|------|----------|
| `POST` | `/Game` | Criar jogo |
| `GET` | `/Game` | Listar todos |
| `PUT` | `/Game/{id}` | Atualizar dados |
| `DELETE` | `/Game/{id}` | Soft delete |
| `PATCH` | `/Game/{id}/Activate` | `Pending → Active` |
| `PATCH` | `/Game/{id}/Finish` | `Active → Finished` |
| `PATCH` | `/Game/{id}/Cancel` | `Pending/Active → Cancelled` |
| `POST` | `/Game/Place` | Criar aposta (debita saldo) |

### Ciclo de status do jogo

```
Pending ──► Active ──► Finished
   │           │
   └───────────┴──► Cancelled
```

---

## 🗄️ Banco de Dados

MySQL com EF Core Migrations. Connection string em `appsettings.json`:

```json
"ConnectionStrings": {
  "Database": "server=localhost; port=3306; database=tigrinho; user=root; password=root;"
}
```

### Seed automático

Ao rodar em `Development`, a aplicação popula o banco automaticamente (se vazio) com:

- 3 usuários com saldo
- 1 jogo `Pending`, 1 `Active` (com apostas), 1 `Finished`

---

## 🚀 Como Executar

```bash
# 1. Restaurar pacotes
dotnet restore

# 2. Aplicar as migrations
dotnet ef database update

# 3. Rodar o projeto (HTTP na porta 5239)
dotnet run --launch-profile http
```

Swagger disponível em: `http://localhost:5239/swagger`

---

## 🧪 Testes

```bash
dotnet test UniBet.Tests
```

53 testes unitários cobrindo Value Objects, regras de domínio das Entities e Use Cases (com repositórios mockados via Moq).

---

## 🎓 Contexto Acadêmico

Projeto desenvolvido como parte da disciplina:

**Arquitetura de Software e Desenvolvimento Fullstack**  
Professor: William Pires de Castro

Objetivo: demonstrar estrutura de API em .NET com DDD, Bounded Contexts, Value Objects e Use Cases — mantendo o escopo simples e totalmente educacional.

---

## 🧩 Status do Projeto

- [x] Estrutura DDD com Bounded Contexts
- [x] MySQL + Migrations
- [x] CRUD de Users e Games
- [x] Value Objects com validação
- [x] Ciclo de vida do jogo (Pending → Active → Finished/Cancelled)
- [x] Apostas com débito de saldo
- [x] Swagger
- [x] Seed de dados para desenvolvimento
- [x] Testes unitários (53 testes)

---

## 👨‍💻 Autor

William Pires de Castro  
Professor • Developer • Admirador oficial de coisas que fazem bip-bop  
🦇 Kisses and Bats 4 Everyone 🦇
