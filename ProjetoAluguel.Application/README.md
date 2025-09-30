# 📗 ProjetoAluguel.Application - Camada de Aplicação

A camada de **Application** (Aplicação) orquestra a lógica de aplicação, implementando o padrão **CQRS** (Command Query Responsibility Segregation) para separar operações de leitura e escrita.

## 📋 Índice

- [Visão Geral](#visão-geral)
- [Estrutura](#estrutura)
- [CQRS](#cqrs)
- [Commands](#commands)
- [Queries](#queries)
- [Handlers](#handlers)
- [Interfaces](#interfaces)
- [Validação](#validação)
- [Exemplos](#exemplos)

## 🎯 Visão Geral

Esta camada é responsável por:

- **Orquestrar** casos de uso da aplicação
- **Implementar CQRS** separando leitura (Query) e escrita (Command)
- **Validar** dados de entrada
- **Coordenar** transações e persistência
- **Mediar** comunicação entre API e Domínio

### Características

- ✅ **CQRS implementado** com MediatR
- ✅ **Separação de responsabilidades** clara
- ✅ **Validação** com FluentValidation
- ✅ **Independente de infraestrutura** - Usa interfaces
- ✅ **Testável** - Fácil de mockar dependências

## 📁 Estrutura

```
ProjetoAluguel.Application/
├── Commands/                        # Comandos (Escrita)
│   ├── User/
│   │   ├── CreateUserCommand.cs
│   │   ├── CreateUserCommandHandler.cs
│   │   ├── UpdateUserCommand.cs
│   │   └── UpdateUserCommandHandler.cs
│   ├── Property/
│   │   ├── CreatePropertyCommand.cs
│   │   └── CreatePropertyCommandHandler.cs
│   └── Contract/
│       ├── CreateContractCommand.cs
│       ├── CreateContractCommandHandler.cs
│       ├── UpdateContractStatusCommand.cs
│       └── UpdateContractStatusCommandHandler.cs
│
├── Queries/                         # Consultas (Leitura)
│   ├── User/
│   │   ├── GetUserByIdQuery.cs
│   │   ├── GetUserByDocumentQuery.cs
│   │   └── GetUsersByTypeQuery.cs
│   ├── Property/
│   │   ├── GetPropertyByIdQuery.cs
│   │   ├── GetPropertiesByLandlordQuery.cs
│   │   └── GetPropertyByContractQuery.cs
│   └── Contract/
│       ├── GetContractByIdQuery.cs
│       └── GetActiveContractsByTenantQuery.cs
│
├── Handlers/                        # Manipuladores CQRS
│   ├── User/
│   │   ├── GetUserByIdQueryHandler.cs
│   │   └── GetUsersByTypeQueryHandler.cs
│   └── Contract/
│       └── GetContractByIdQueryHandler.cs
│
├── Common/                          # Interfaces base
│   ├── ICommand.cs
│   ├── ICommandHandler.cs
│   ├── IQuery.cs
│   └── IQueryHandler.cs
│
├── Interfaces/                      # Contratos de repositório
│   ├── IUserRepository.cs
│   ├── IPropertyRepository.cs
│   ├── IContractRepository.cs
│   └── IPaymentRepository.cs
│
├── Validators/                      # Validadores (Futuro)
│   ├── CreateUserCommandValidator.cs
│   └── CreatePropertyCommandValidator.cs
│
└── Extensions/
    └── ApplicationServiceRegistration.cs

Nota: Commands e Queries já atuam como DTOs de Request
Nota: Para Response DTOs, considerar criar pasta DTOs/Responses (futuro)
```

## 🔄 CQRS

### O que é CQRS?

**CQRS** (Command Query Responsibility Segregation) é um padrão que separa:

- **Commands** (Comandos) - Operações de **escrita** que modificam o estado
- **Queries** (Consultas) - Operações de **leitura** que retornam dados

### Benefícios

- ✅ **Escalabilidade** - Leitura e escrita podem ser otimizadas separadamente
- ✅ **Clareza** - Intenções são explícitas
- ✅ **Manutenibilidade** - Código mais organizado
- ✅ **Testabilidade** - Fácil de testar isoladamente

### Fluxo CQRS

```
┌──────────┐         ┌──────────┐         ┌────────────┐
│   API    │ ──────> │ MediatR  │ ──────> │  Handler   │
└──────────┘         └──────────┘         └────────────┘
     │                                            │
     │                                            │
     ▼                                            ▼
 Command/Query                            Repository/Domain
```

## 📝 Commands

Commands representam **intenções de mudança** no sistema.

### Estrutura de um Command

```csharp
public class CreateUserCommand : ICommand<Guid>
{
    public string Name { get; set; }
    public string Document { get; set; }
    public UserTypeEnum UserType { get; set; }
}
```

**Características:**
- Implementa `ICommand<TResponse>`
- Nome no imperativo (Create, Update, Delete)
- Contém apenas dados necessários para a operação
- Retorna resultado da operação

### Commands Disponíveis

#### User Commands

**CreateUserCommand**
```csharp
// Cria um novo usuário
public class CreateUserCommand : ICommand<Guid>
{
    public string Name { get; set; }
    public string Document { get; set; }
    public UserTypeEnum UserType { get; set; }
}
// Retorna: ID do usuário criado
```

**UpdateUserCommand**
```csharp
// Atualiza dados de um usuário
public class UpdateUserCommand : ICommand<bool>
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Document { get; set; }
}
// Retorna: true se sucesso, false se não encontrado
```

#### Property Commands

**CreatePropertyCommand**
```csharp
// Cadastra novo imóvel
public class CreatePropertyCommand : ICommand<Guid>
{
    public Address Address { get; set; }
    public string Description { get; set; }
    public List<string> ImagesUrl { get; set; }
    public Guid LandlordId { get; set; }
}
// Retorna: ID do imóvel criado
```

#### Contract Commands

**CreateContractCommand**
```csharp
// Cria novo contrato de aluguel
public class CreateContractCommand : ICommand<Guid>
{
    public Guid PropertyId { get; set; }
    public Guid TenantId { get; set; }
    public DateTime StartDate { get; set; }
    public int ContractTime { get; set; }
    public decimal MonthlyRent { get; set; }
    public decimal DepositAmount { get; set; }
}
// Retorna: ID do contrato criado
```

**UpdateContractStatusCommand**
```csharp
// Atualiza status do contrato
public class UpdateContractStatusCommand : ICommand<bool>
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; }
}
// Retorna: true se sucesso
```

## 🔍 Queries

Queries representam **solicitações de dados** sem modificar o estado.

### Estrutura de uma Query

```csharp
public class GetUserByIdQuery : IQuery<Domain.Entities.User>
{
    public Guid Id { get; set; }
}
```

**Características:**
- Implementa `IQuery<TResponse>`
- Nome no presente/gerúndio (Get, Find, List)
- Contém filtros e parâmetros de busca
- Retorna dados solicitados

### Queries Disponíveis

#### User Queries

**GetUserByIdQuery**
```csharp
// Busca usuário por ID
public class GetUserByIdQuery : IQuery<Domain.Entities.User>
{
    public Guid Id { get; set; }
}
// Retorna: User ou null
```

**GetUserByDocumentQuery**
```csharp
// Busca usuário por documento (CPF/CNPJ)
public class GetUserByDocumentQuery : IQuery<Domain.Entities.User>
{
    public string Document { get; set; }
}
// Retorna: User ou null
```

**GetUsersByTypeQuery**
```csharp
// Lista usuários por tipo
public class GetUsersByTypeQuery : IQuery<List<Domain.Entities.User>>
{
    public UserTypeEnum UserType { get; set; }
}
// Retorna: Lista de usuários
```

#### Property Queries

**GetPropertyByIdQuery**
```csharp
// Busca imóvel por ID
public class GetPropertyByIdQuery : IQuery<Domain.Entities.Property>
{
    public Guid Id { get; set; }
}
// Retorna: Property ou null
```

**GetPropertiesByLandlordQuery**
```csharp
// Lista imóveis de um proprietário
public class GetPropertiesByLandlordQuery : IQuery<List<Domain.Entities.Property>>
{
    public Guid LandlordId { get; set; }
}
// Retorna: Lista de imóveis
```

**GetPropertyByContractQuery**
```csharp
// Busca imóvel por contrato
public class GetPropertyByContractQuery : IQuery<Domain.Entities.Property>
{
    public Guid ContractId { get; set; }
}
// Retorna: Property ou null
```

#### Contract Queries

**GetContractByIdQuery**
```csharp
// Busca contrato por ID
public class GetContractByIdQuery : IQuery<Domain.Entities.Contract>
{
    public Guid Id { get; set; }
}
// Retorna: Contract ou null
```

**GetActiveContractsByTenantQuery**
```csharp
// Lista contratos ativos de um inquilino
public class GetActiveContractsByTenantQuery : IQuery<List<Domain.Entities.Contract>>
{
    public Guid TenantId { get; set; }
}
// Retorna: Lista de contratos ativos
```

## ⚙️ Handlers

Handlers são responsáveis por **executar** Commands e Queries.

### Command Handler

```csharp
public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, Guid>
{
    private readonly IUserRepository _userRepository;

    public CreateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // 1. Criar entidade de domínio
        var user = new Domain.Entities.User
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Document = request.Document,
            UserType = request.UserType,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // 2. Persistir no repositório
        var createdUser = await _userRepository.CreateAsync(user);

        // 3. Retornar resultado
        return createdUser.Id;
    }
}
```

### Query Handler

```csharp
public class GetUserByIdQueryHandler : IQueryHandler<GetUserByIdQuery, Domain.Entities.User>
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Domain.Entities.User> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        // Buscar e retornar diretamente
        return await _userRepository.GetByIdAsync(request.Id);
    }
}
```

## 🔌 Interfaces

As interfaces definem os **contratos** entre Application e Infrastructure.

### IUserRepository

```csharp
public interface IUserRepository
{
    Task<User> GetByIdAsync(Guid id);
    Task<User> GetByDocumentAsync(string document);
    Task<List<User>> GetByTypeAsync(UserTypeEnum userType);
    Task<User> CreateAsync(User user);
    Task<User> UpdateAsync(User user);
    Task<bool> DeleteAsync(Guid id);
}
```

### IPropertyRepository

```csharp
public interface IPropertyRepository
{
    Task<Property> GetByIdAsync(Guid id);
    Task<List<Property>> GetByLandlordIdAsync(Guid landlordId);
    Task<Property> GetByContractIdAsync(Guid contractId);
    Task<Property> CreateAsync(Property property);
    Task<Property> UpdateAsync(Property property);
    Task<bool> DeleteAsync(Guid id);
}
```

### IContractRepository

```csharp
public interface IContractRepository
{
    Task<Contract> GetByIdAsync(Guid id);
    Task<List<Contract>> GetActiveByTenantIdAsync(Guid tenantId);
    Task<List<Contract>> GetByPropertyIdAsync(Guid propertyId);
    Task<Contract> CreateAsync(Contract contract);
    Task<Contract> UpdateAsync(Contract contract);
    Task<bool> DeleteAsync(Guid id);
}
```

### IPaymentRepository

```csharp
public interface IPaymentRepository
{
    Task<Payment> GetByIdAsync(Guid id);
    Task<List<Payment>> GetByContractIdAsync(Guid contractId);
    Task<List<Payment>> GetPendingByTenantIdAsync(Guid tenantId);
    Task<Payment> CreateAsync(Payment payment);
    Task<Payment> UpdateAsync(Payment payment);
    Task<bool> DeleteAsync(Guid id);
}
```

## ✅ Validação

Validações são feitas usando **FluentValidation** (a ser implementado).

### Exemplo de Validator

```csharp
public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .MinimumLength(3).WithMessage("Nome deve ter no mínimo 3 caracteres");

        RuleFor(x => x.Document)
            .NotEmpty().WithMessage("Documento é obrigatório")
            .Must(BeValidDocument).WithMessage("Documento inválido");

        RuleFor(x => x.UserType)
            .IsInEnum().WithMessage("Tipo de usuário inválido");
    }

    private bool BeValidDocument(string document)
    {
        // Lógica de validação de CPF/CNPJ
        return !string.IsNullOrWhiteSpace(document) && document.Length >= 11;
    }
}
```

## 🎯 Exemplos de Uso

### Criando um Usuário

```csharp
// 1. Controller recebe request
[HttpPost]
public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command)
{
    // 2. MediatR envia para o handler
    var userId = await _mediator.Send(command);
    
    // 3. Retorna resposta
    return CreatedAtAction(nameof(GetUserById), new { id = userId }, userId);
}

// Handler processa
public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
{
    var user = new User
    {
        Id = Guid.NewGuid(),
        Name = request.Name,
        Document = request.Document,
        UserType = request.UserType
    };

    var createdUser = await _userRepository.CreateAsync(user);
    return createdUser.Id;
}
```

### Buscando um Usuário

```csharp
// 1. Controller recebe request
[HttpGet("{id}")]
public async Task<IActionResult> GetUserById(Guid id)
{
    // 2. Cria query
    var query = new GetUserByIdQuery { Id = id };
    
    // 3. MediatR envia para o handler
    var user = await _mediator.Send(query);
    
    if (user == null)
        return NotFound();
    
    return Ok(user);
}

// Handler processa
public async Task<User> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
{
    return await _userRepository.GetByIdAsync(request.Id);
}
```

## 🧩 Building Blocks (Common)

### ICommand

```csharp
public interface ICommand<out TResponse> : IRequest<TResponse>
{
}
```

### ICommandHandler

```csharp
public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
}
```

### IQuery

```csharp
public interface IQuery<out TResponse> : IRequest<TResponse>
{
}
```

### IQueryHandler

```csharp
public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
}
```

## 📦 Registro de Dependências

```csharp
public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Registrar MediatR
        services.AddMediatR(cfg => 
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
        });

        // Registrar FluentValidation
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        return services;
    }
}
```

## 🔄 Evolução Futura

### Behaviors (Planejado)

```csharp
// Logging Behavior
public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
{
    // Log todas as requisições
}

// Validation Behavior
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
{
    // Valida automaticamente antes de executar
}

// Performance Behavior
public class PerformanceBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
{
    // Monitora performance dos handlers
}
```

### Domain Events (Planejado)

```csharp
// Publicar eventos de domínio
public class CreateContractCommandHandler : ICommandHandler<CreateContractCommand, Guid>
{
    public async Task<Guid> Handle(CreateContractCommand request, CancellationToken cancellationToken)
    {
        var contract = new Contract(...);
        await _contractRepository.CreateAsync(contract);
        
        // Publicar evento
        await _mediator.Publish(new ContractCreatedEvent(contract.Id));
        
        return contract.Id;
    }
}
```

## 📦 DTOs vs Commands/Queries

### Atualmente no Projeto

**Commands e Queries JÁ são DTOs!**

```csharp
// Command é um DTO de REQUEST
public class CreateUserCommand : ICommand<Guid>
{
    public string Name { get; set; }
    public string Document { get; set; }
    public UserTypeEnum UserType { get; set; }
}

// Controller usa o Command diretamente
[HttpPost]
public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command)
{
    var userId = await _mediator.Send(command);
    return Ok(userId);
}
```

### Quando Adicionar DTOs de Response?

Se você NÃO quiser expor as entidades de domínio diretamente:

```csharp
// ProjetoAluguel.Application/DTOs/Responses/UserResponse.cs
public class UserResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Document { get; set; }
    public string UserType { get; set; } // String ao invés de Enum
    public List<ContactResponse> Contacts { get; set; }
}

// Usar AutoMapper para converter
var user = await _mediator.Send(query);
var response = _mapper.Map<UserResponse>(user);
return Ok(response);
```

### Decisão de Arquitetura

**Opção 1: Retornar Entidades Diretamente** (Atual)
- ✅ Mais simples e direto
- ✅ Menos código para manter
- ⚠️ Acopla API ao modelo de domínio

**Opção 2: Usar Response DTOs** (Recomendado para produção)
- ✅ Desacoplamento total
- ✅ Controle fino sobre o que expor
- ✅ Versionamento mais fácil
- ⚠️ Mais código (DTOs + Mapping)

## 🎯 Boas Práticas

1. **Um Handler por Command/Query** - Responsabilidade única
2. **Handlers leves** - Delegam lógica complexa ao domínio
3. **Validação antecipada** - Usar FluentValidation
4. **Retornos específicos** - Considerar DTOs para desacoplar API do domínio
5. **Async/Await** - Sempre operações assíncronas
6. **Commands/Queries são DTOs** - Não duplicar com DTOs de Request

---

**Desenvolvido seguindo CQRS e Clean Architecture**
