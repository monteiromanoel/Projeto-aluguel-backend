# Arquitetura de Injeção de Dependência

## Visão Geral

Este projeto implementa uma arquitetura de injeção de dependência escalável e bem organizada, seguindo os princípios SOLID e as melhores práticas do .NET.

## Estrutura da Arquitetura

### 1. **Camadas e Responsabilidades**

```
ProjetoAluguel/
├── Application/           # Camada de Aplicação
│   ├── Extensions/        # Configurações específicas da aplicação
│   └── Interfaces/        # Interfaces da camada de aplicação
├── Infrastructure/        # Camada de Infraestrutura
│   ├── Extensions/        # Configurações de infraestrutura
│   ├── Services/          # Serviços de infraestrutura
│   ├── Middleware/        # Middleware personalizado
│   └── Configuration/     # Configuração centralizada
└── Program.cs            # Ponto de entrada da aplicação
```

### 2. **Principais Componentes**

#### **ServiceConfigurationBuilder**
- Configuração centralizada de todos os serviços
- Orquestra a configuração de todas as camadas
- Ponto único de configuração no `Program.cs`

#### **ApplicationServiceRegistration**
- Configura MediatR para CQRS
- Registra FluentValidation
- Configura serviços específicos da aplicação

#### **InfrastructureServiceRegistration**
- Configura Entity Framework Core
- Registra repositórios
- Configura serviços de infraestrutura (Email, Cache, FileStorage)
- Implementa Unit of Work

### 3. **Serviços Implementados**

#### **Repositórios**
- `IUserRepository` → `UserRepository`
- `IPropertyRepository` → `PropertyRepository`
- `IContractRepository` → `ContractRepository`
- `IPaymentRepository` → `PaymentRepository`

#### **Serviços de Infraestrutura**
- `IEmailService` → `EmailService`
- `IFileStorageService` → `FileStorageService`
- `ICacheService` → `CacheService`
- `IUnitOfWork` → `UnitOfWork`

#### **Middleware**
- `ExceptionHandlingMiddleware` - Tratamento global de exceções
- `RequestLoggingMiddleware` - Logging de requisições

### 4. **Configurações**

#### **appsettings.json**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "..."
  },
  "FileStorage": {
    "Path": "wwwroot/uploads",
    "MaxFileSize": 10485760
  },
  "Email": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587
  },
  "Cache": {
    "DefaultExpirationMinutes": 30
  }
}
```

## Como Adicionar Novos Serviços

### 1. **Adicionar Interface**
```csharp
// ProjetoAluguel.Application/Interfaces/INewService.cs
public interface INewService
{
    Task DoSomethingAsync();
}
```

### 2. **Implementar Serviço**
```csharp
// ProjetoAluguel.Infrastructure/Services/NewService.cs
public class NewService : INewService
{
    public async Task DoSomethingAsync()
    {
        // Implementação
    }
}
```

### 3. **Registrar no DI**
```csharp
// ProjetoAluguel.Infrastructure/Extensions/InfrastructureServiceRegistration.cs
services.AddScoped<INewService, NewService>();
```

## Vantagens desta Arquitetura

### ✅ **Escalabilidade**
- Fácil adição de novos serviços
- Separação clara de responsabilidades
- Configuração modular

### ✅ **Manutenibilidade**
- Código organizado por camadas
- Configuração centralizada
- Fácil localização de dependências

### ✅ **Testabilidade**
- Interfaces bem definidas
- Fácil mock de dependências
- Injeção de dependência nativa

### ✅ **Flexibilidade**
- Configuração por ambiente
- Middleware personalizado
- Serviços opcionais

## Exemplos de Uso

### **No Controller**
```csharp
[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;

    public UserController(IMediator mediator, IUnitOfWork unitOfWork, IEmailService emailService)
    {
        _mediator = mediator;
        _unitOfWork = unitOfWork;
        _emailService = emailService;
    }
}
```

### **No Handler**
```csharp
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;

    public CreateUserCommandHandler(IUnitOfWork unitOfWork, IEmailService emailService)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
    }
}
```

## Monitoramento e Health Checks

- **Health Check**: `/health`
- **Swagger**: `/` (raiz)
- **Logs**: Configurados por nível
- **Métricas**: Request/Response logging

Esta arquitetura garante que o projeto seja escalável, maintível e fácil de testar, seguindo as melhores práticas do .NET e padrões de arquitetura limpa.
