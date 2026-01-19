# 🏠 ProjetoAluguel - Sistema de Gestão de Aluguéis

[![.NET 8.0](https://img.shields.io/badge/.NET-8.0-purple.svg)](https://dotnet.microsoft.com/download)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-13+-blue.svg)](https://www.postgresql.org/)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

Sistema completo de gestão de aluguéis de imóveis desenvolvido com arquitetura limpa, CQRS e Domain-Driven Design (DDD).

## 📋 Índice

- [Visão Geral](#-visão-geral)
- [Arquitetura](#-arquitetura)
- [Tecnologias](#-tecnologias)
- [Estrutura do Projeto](#-estrutura-do-projeto)
- [Começando](#-começando)
- [Configuração](#-configuração)
- [Endpoints da API](#-endpoints-da-api)
- [Padrões e Práticas](#-padrões-e-práticas)
- [Contribuindo](#-contribuindo)

## 🎯 Visão Geral

O **ProjetoAluguel** é uma solução robusta e escalável para gerenciar aluguéis de imóveis, incluindo:

- 👥 **Gestão de Usuários** - Proprietários e inquilinos
- 🏢 **Gestão de Imóveis** - Cadastro e controle de propriedades
- 📝 **Gestão de Contratos** - Contratos de aluguel com versionamento e templates
- 📄 **Renderização de Documentos** - Geração de contratos em HTML, PDF e texto
- 💰 **Gestão de Pagamentos** - Controle de pagamentos e inadimplência

### Características Principais

- ✅ **Arquitetura Limpa** - Separação clara de responsabilidades
- ✅ **CQRS** - Command Query Responsibility Segregation
- ✅ **DDD** - Domain-Driven Design com agregados e entidades
- ✅ **Repository Pattern** - Abstração do acesso a dados
- ✅ **Unit of Work** - Gerenciamento de transações
- ✅ **Dependency Injection** - Injeção de dependência nativa do .NET
- ✅ **API RESTful** - Endpoints bem estruturados
- ✅ **Swagger/OpenAPI** - Documentação automática da API
- ✅ **Renderização de Documentos** - Geração de contratos em múltiplos formatos (HTML, PDF, Texto)

## 🏗️ Arquitetura

O projeto segue os princípios de **Clean Architecture** e **CQRS**, organizado em camadas:

```
┌─────────────────────────────────────────────────────┐
│                  API Layer                          │
│            (ProjetoAluguel.Controllers)             │
│  - Controllers                                      │
│  - DTOs                                             │
│  - Middleware                                       │
└─────────────────────┬───────────────────────────────┘
                      │
┌─────────────────────▼───────────────────────────────┐
│              Application Layer                      │
│          (ProjetoAluguel.Application)               │
│  - Commands & Handlers                              │
│  - Queries & Handlers                               │
│  - Validators                                       │
│  - Interfaces                                       │
└─────────────────────┬───────────────────────────────┘
                      │
┌─────────────────────▼───────────────────────────────┐
│               Domain Layer                          │
│            (ProjetoAluguel.Domain)                  │
│  - Entities                                         │
│  - Value Objects                                    │
│  - Domain Events                                    │
│  - Enums                                            │
└─────────────────────┬───────────────────────────────┘
                      │
┌─────────────────────▼───────────────────────────────┐
│           Infrastructure Layer                      │
│        (ProjetoAluguel.Infrastructure)              │
│  - DbContext (EF Core)                              │
│  - Repositories                                     │
│  - External Services                                │
│  - Persistence                                      │
└─────────────────────────────────────────────────────┘
```

### Fluxo de Dados (CQRS)

```
┌──────────┐         ┌──────────┐         ┌────────────┐
│ Cliente  │ ──────> │   API    │ ──────> │  MediatR   │
└──────────┘         └──────────┘         └────────────┘
                                                  │
                         ┌────────────────────────┴────────────────────────┐
                         │                                                 │
                    ┌────▼─────┐                                    ┌──────▼──────┐
                    │ Command  │                                    │    Query    │
                    │ Handler  │                                    │   Handler   │
                    └────┬─────┘                                    └──────┬──────┘
                         │                                                 │
                    ┌────▼─────┐                                    ┌──────▼──────┐
                    │Repository│                                    │ Repository  │
                    │  Write   │                                    │    Read     │
                    └────┬─────┘                                    └──────┬──────┘
                         │                                                 │
                         └────────────────────┬────────────────────────────┘
                                              │
                                         ┌────▼─────┐
                                         │ Database │
                                         └──────────┘
```

## 🚀 Tecnologias

### Backend
- **.NET 8.0** - Framework principal
- **C# 12** - Linguagem de programação
- **ASP.NET Core** - Web API
- **Entity Framework Core 8.0** - ORM
- **PostgreSQL** - Banco de dados
- **MediatR** - Implementação de CQRS
- **FluentValidation** - Validação de dados
- **Swashbuckle** - Documentação Swagger/OpenAPI
- **QuestPDF** - Geração de documentos PDF

### Arquitetura e Padrões
- **Clean Architecture**
- **CQRS** (Command Query Responsibility Segregation)
- **DDD** (Domain-Driven Design)
- **Repository Pattern**
- **Unit of Work Pattern**
- **Dependency Injection**

## 📁 Estrutura do Projeto

```
ProjetoAluguel/
├── 📁 ProjetoAluguel.Domain/              # Camada de Domínio
│   ├── Entities/                          # Entidades do domínio
│   │   ├── User.cs
│   │   ├── Property.cs
│   │   ├── Contract.cs
│   │   ├── ContractTemplate.cs
│   │   ├── ContractTemplateVersion.cs
│   │   ├── Payment.cs
│   │   ├── Address.cs
│   │   └── Contact.cs
│   ├── Enums/                             # Enumerações
│   │   ├── UserTypeEnum.cs
│   │   ├── ContactTypeEnum.cs
│   │   ├── PropertyTypeEnum.cs
│   │   ├── RenderingTypeEnum.cs
│   │   └── UnderlineSize.cs
│   ├── Events/                            # Domain Events
│   ├── Exceptions/                        # Exceções de domínio
│   ├── Services/                          # Serviços de domínio
│   └── README.md                          # Documentação da camada
│
├── 📁 ProjetoAluguel.Application/         # Camada de Aplicação
│   ├── Commands/                          # Comandos (escrita)
│   │   ├── User/
│   │   │   ├── CreateUserCommand.cs
│   │   │   └── UpdateUserCommand.cs
│   │   ├── Property/
│   │   │   └── CreatePropertyCommand.cs
│   │   ├── Contract/
│   │   │   ├── CreateContractCommand.cs
│   │   │   ├── UpdateContractStatusCommand.cs
│   │   │   └── RenderingContractCommand.cs
│   │   ├── ContractTemplate/
│   │   │   └── CreateContractTemplateCommand.cs
│   │   └── ContractTemplateVersion/
│   │       ├── CreateContractTemplateVersionCommand.cs
│   │       └── CreateNewContractVersionCommand.cs
│   ├── Queries/                           # Consultas (leitura)
│   │   ├── User/
│   │   │   ├── GetUserByIdQuery.cs
│   │   │   ├── GetUserByDocumentQuery.cs
│   │   │   └── GetUsersByTypeQuery.cs
│   │   ├── Property/
│   │   │   ├── GetPropertyByIdQuery.cs
│   │   │   ├── GetPropertiesByLandlordQuery.cs
│   │   │   └── GetPropertyByContractQuery.cs
│   │   └── Contract/
│   │       ├── GetContractByIdQuery.cs
│   │       ├── GetActiveContractsByTenantQuery.cs
│   │       └── RenderingContractQuery.cs
│   ├── Handlers/                          # Manipuladores CQRS
│   ├── Validators/                        # Validadores FluentValidation
│   ├── DTOs/                              # Data Transfer Objects
│   │   ├── User/
│   │   ├── Property/
│   │   ├── Contract/
│   │   ├── ContractTemplateVersion/
│   │   ├── Address/
│   │   └── Contact/
│   ├── Documents/                         # Estruturas de documentos
│   │   ├── Contract/
│   │   └── RenderingDocument/
│   ├── Behaviors/                         # Pipeline behaviors do MediatR
│   ├── Interfaces/                        # Interfaces de repositórios
│   ├── Common/                            # Interfaces base (ICommand, IQuery)
│   ├── Extensions/                        # Extensions para DI
│   └── README.md                          # Documentação da camada
│
├── 📁 ProjetoAluguel.Infrastructure/      # Camada de Infraestrutura
│   ├── Data/                              # DbContext
│   │   └── ApplicationDbContext.cs
│   ├── Persistence/                       # Implementações de repositórios
│   │   ├── Repositories/
│   │   ├── Configuration/
│   │   └── UnitOfWork.cs
│   ├── Rendering/                         # Módulo de renderização
│   │   ├── DocumentGenerators/
│   │   │   ├── Html/
│   │   │   ├── Pdf/
│   │   │   └── RawText/
│   │   ├── Factory/
│   │   ├── Formatting/
│   │   ├── Parsing/
│   │   ├── Template/
│   │   └── RenderingModule.cs
│   ├── Services/                          # Serviços de infraestrutura
│   │   ├── EmailService.cs
│   │   ├── CacheService.cs
│   │   └── FileStorageService.cs
│   ├── Middleware/                        # Middleware customizado
│   │   ├── ExceptionHandlingMiddleware.cs
│   │   └── RequestLoggingMiddleware.cs
│   ├── Configuration/                     # Configuração centralizada
│   │   └── ServiceConfigurationBuilder.cs
│   ├── Extensions/                        # Extensions para DI
│   │   ├── InfrastructureServiceRegistration.cs
│   │   ├── ServiceCollectionExtensions.cs
│   │   └── ServiceRegistrationExtensions.cs
│   ├── Migrations/                        # Migrations do EF Core
│   ├── Storage/                           # Armazenamento de arquivos
│   ├── Messaging/                         # Mensageria (futuro)
│   ├── Notifications/                     # Notificações (futuro)
│   ├── README.md                          # Documentação da camada
│   └── README-DI.md                       # Documentação de DI
│
├── 📁 ProjetoAluguel.Controllers/         # Camada de API
│   ├── Controllers/                       # Controllers da API
│   │   ├── Base/
│   │   │   └── BaseController.cs
│   │   ├── UserController.cs
│   │   ├── PropertyController.cs
│   │   ├── ContractController.cs
│   │   └── ContractTemplateController.cs
│   ├── Program.cs                         # Configuração da aplicação
│   ├── appsettings.json                   # Configurações da aplicação
│   └── README.md                          # Documentação da camada
│
├── 📄 README.md                           # Este arquivo
├── 📄 ARCHITECTURE-DECISIONS.md           # Decisões arquiteturais
├── 📄 .gitignore
└── 📄 ProjetoAluguel.sln                  # Solution
```

## 🚀 Começando

### Pré-requisitos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL 13+](https://www.postgresql.org/download/)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) ou [VS Code](https://code.visualstudio.com/)
- [Git](https://git-scm.com/)

### Instalação

1. **Clone o repositório**
   ```bash
   git clone https://github.com/seu-usuario/ProjetoAluguel.git
   cd ProjetoAluguel
   ```

2. **Restaure os pacotes NuGet**
   ```bash
   dotnet restore
   ```

3. **Configure o banco de dados**
   
   Edite o arquivo `ProjetoAluguel.Controllers/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=ProjetoAluguelDB;Username=postgres;Password=sua_senha;Port=5432;"
     }
   }
   ```

4. **Execute as migrations**
   ```bash
   dotnet ef migrations add InitialCreate --project ProjetoAluguel.Infrastructure --startup-project ProjetoAluguel.Controllers
   dotnet ef database update --project ProjetoAluguel.Infrastructure --startup-project ProjetoAluguel.Controllers
   ```

5. **Execute a aplicação**
   ```bash
   dotnet run --project ProjetoAluguel.Controllers
   ```

6. **Acesse a documentação Swagger**
   
   Abra o navegador em: `https://localhost:7000` ou `http://localhost:5139`

## ⚙️ Configuração

### Configurações Disponíveis (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Sua connection string do PostgreSQL"
  },
  "FileStorage": {
    "Path": "wwwroot/uploads",
    "MaxFileSize": 10485760,
    "AllowedExtensions": [".jpg", ".jpeg", ".png", ".pdf"]
  },
  "Email": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SmtpUsername": "seu_email@gmail.com",
    "SmtpPassword": "sua_senha_app"
  },
  "Cache": {
    "DefaultExpirationMinutes": 30,
    "MaxSize": 100
  },
  "EnableSensitiveDataLogging": false,
  "EnableDetailedErrors": false
}
```

### Variáveis de Ambiente

Para ambientes de produção, é recomendado usar variáveis de ambiente:

```bash
export ConnectionStrings__DefaultConnection="sua_connection_string"
export Email__SmtpPassword="sua_senha"
```

## 📡 Endpoints da API

### Usuários (`/api/user`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/user/{id}` | Busca usuário por ID |
| GET | `/api/user/document/{document}` | Busca usuário por documento |
| POST | `/api/user/create` | Cria novo usuário |
| PUT | `/api/user/update` | Atualiza usuário (requer ID no body) |

### Imóveis (`/api/property`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/property/{id}` | Busca imóvel por ID |
| GET | `/api/property/landlord/{landlordId}` | Lista imóveis por proprietário |
| GET | `/api/property/contract/{contractId}` | Busca imóvel por contrato |
| POST | `/api/property/create` | Cadastra novo imóvel |

### Contratos (`/api/contract`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/contract/{id}` | Busca contrato por ID |
| GET | `/api/contract/tenant/{tenantId}/active` | Lista contratos ativos por inquilino |
| POST | `/api/contract/create` | Cria novo contrato |
| PUT | `/api/contract/{id}/status` | Atualiza status do contrato |
| POST | `/api/contract/render` | Renderiza contrato em diferentes formatos (HTML, PDF, Texto) |

### Templates de Contrato (`/api/contracttemplate`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| POST | `/api/contracttemplate/create-template` | Cria novo template de contrato |
| POST | `/api/contracttemplate/create-template-version` | Cria nova versão do template |
| POST | `/api/contracttemplate/create-new-version` | Cria nova versão baseada em contrato existente |

### Exemplo de Request

**POST /api/user/create**
```json
{
  "name": "João Silva",
  "document": "12345678901",
  "userType": 1,
  "address": {
    "street": "Rua Exemplo",
    "number": "123",
    "city": "São Paulo",
    "state": "SP",
    "zipCode": "01234-567"
  },
  "contacts": [
    {
      "type": 1,
      "value": "joao@example.com"
    }
  ]
}
```

**Response (201 Created)**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "João Silva",
  "document": "12345678901",
  "userType": 1,
  "contacts": [],
  "address": {
    "street": "Rua Exemplo",
    "number": "123",
    "city": "São Paulo",
    "state": "SP",
    "zipCode": "01234-567"
  },
  "createdAt": "2025-01-01T10:00:00Z",
  "updatedAt": "2025-01-01T10:00:00Z"
}
```

**POST /api/contract/render**
```json
{
  "contractId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "renderingType": 1
}
```

**Response (200 OK)**
- Para PDF: Retorna arquivo binário com `Content-Type: application/pdf`
- Para HTML: Retorna texto HTML com `Content-Type: text/html`
- Para Texto: Retorna texto formatado com `Content-Type: text/plain`

## 🎯 Padrões e Práticas

### CQRS

O projeto separa completamente operações de leitura (Queries) e escrita (Commands):

**Command (Escrita)**
```csharp
public class CreateUserCommand : ICommand<Guid>
{
    public string Name { get; set; }
    public string Document { get; set; }
    public UserTypeEnum UserType { get; set; }
}
```

**Query (Leitura)**
```csharp
public class GetUserByIdQuery : IQuery<Domain.Entities.User>
{
    public Guid Id { get; set; }
}
```

### Repository Pattern

```csharp
public interface IUserRepository
{
    Task<User> GetByIdAsync(Guid id);
    Task<User> CreateAsync(User user);
    Task<User> UpdateAsync(User user);
    Task<bool> DeleteAsync(Guid id);
}
```

### Unit of Work

```csharp
await _unitOfWork.BeginTransactionAsync();
try
{
    await _unitOfWork.Users.CreateAsync(user);
    await _unitOfWork.SaveChangesAsync();
    await _unitOfWork.CommitTransactionAsync();
}
catch
{
    await _unitOfWork.RollbackTransactionAsync();
    throw;
}
```

### Dependency Injection

A injeção de dependência é configurada de forma centralizada através do `ServiceConfigurationBuilder`:

```csharp
// Program.cs
builder.Services.ConfigureServices(builder.Configuration);
builder.Services.AddRendering(); // Módulo de renderização
```

A configuração é feita em camadas:
- **Application Layer** - Configura MediatR, FluentValidation e serviços da aplicação
- **Infrastructure Layer** - Configura EF Core, repositórios, serviços de infraestrutura e middleware
- **Rendering Module** - Configura geradores de documentos (HTML, PDF, Texto)

Veja mais detalhes em [Infrastructure/README-DI.md](ProjetoAluguel.Infrastructure/README-DI.md).

### Renderização de Documentos

O sistema possui um módulo completo de renderização de contratos que suporta múltiplos formatos:

- **HTML** - Para visualização web
- **PDF** - Para impressão e arquivamento (usando QuestPDF)
- **Texto** - Para formatação simples

```csharp
// Exemplo de uso
var command = new RenderingContractCommand 
{
    ContractId = contractId,
    RenderingType = RenderingTypeEnum.PDF
};
var result = await _mediator.Send(command);
```

## 📚 Documentação das Camadas

Cada camada possui sua própria documentação detalhada:

- [📘 Domain Layer](ProjetoAluguel.Domain/README.md) - Entidades, Value Objects e regras de negócio
- [📗 Application Layer](ProjetoAluguel.Application/README.md) - Commands, Queries e Handlers
- [📙 Infrastructure Layer](ProjetoAluguel.Infrastructure/README.md) - Persistência e serviços externos
- [📕 API Layer](ProjetoAluguel.Controllers/README.md) - Controllers e configuração da API
- [🏗️ Decisões Arquiteturais](ARCHITECTURE-DECISIONS.md) - Documentação das decisões arquiteturais do projeto

## 🧪 Testes

```bash
# Executar todos os testes
dotnet test

# Executar testes com cobertura
dotnet test /p:CollectCoverage=true
```

## 🔒 Segurança

- ✅ Validação de dados com FluentValidation
- ✅ Tratamento global de exceções
- ✅ Logging de requisições
- ✅ Proteção contra SQL Injection (EF Core)
- ⚠️ Autenticação/Autorização (a ser implementado)

## 📈 Performance

- ✅ Cache em memória configurado
- ✅ Queries otimizadas com EF Core
- ✅ Compressão de resposta
- ✅ Async/Await em todas as operações I/O
- ✅ Renderização assíncrona de documentos
- ✅ Lazy loading configurado no EF Core

## 🤝 Contribuindo

1. Faça um Fork do projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

### Convenções de Código

- Use **PascalCase** para classes, métodos e propriedades públicas
- Use **camelCase** para variáveis locais e parâmetros
- Siga os princípios **SOLID**
- Escreva **testes unitários** para novas funcionalidades

## 📝 Licença

Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.

## 👥 Autores

- **Seu Nome** - *Desenvolvimento Inicial* - [GitHub](https://github.com/seu-usuario)

## 🙏 Agradecimentos

- Comunidade .NET
- Clean Architecture by Robert C. Martin
- Domain-Driven Design by Eric Evans

---

**Desenvolvido com ❤️ e C#**
