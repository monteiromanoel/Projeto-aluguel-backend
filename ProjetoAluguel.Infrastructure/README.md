# 📙 ProjetoAluguel.Infrastructure - Camada de Infraestrutura

A camada de **Infrastructure** (Infraestrutura) é responsável por toda a interação com recursos externos, persistência de dados, serviços de terceiros e implementações técnicas.

## 📋 Índice

- [Visão Geral](#visão-geral)
- [Estrutura](#estrutura)
- [Persistência](#persistência)
- [Repositórios](#repositórios)
- [Serviços](#serviços)
- [Middleware](#middleware)
- [Configuração](#configuração)
- [Migrations](#migrations)

## 🎯 Visão Geral

Esta camada implementa os **detalhes técnicos** e **infraestrutura** necessária para a aplicação funcionar:

- **Persistência** - Entity Framework Core + PostgreSQL
- **Repositórios** - Implementação dos contratos definidos na Application
- **Unit of Work** - Gerenciamento de transações
- **Serviços Externos** - Email, Cache, File Storage
- **Middleware** - Logging, Exception Handling
- **Injeção de Dependência** - Configuração centralizada

### Características

- ✅ **Entity Framework Core** - ORM moderno e performático
- ✅ **PostgreSQL** - Banco de dados robusto
- ✅ **Repository Pattern** - Abstração do acesso a dados
- ✅ **Unit of Work** - Transações ACID
- ✅ **Dependency Injection** - Configuração modular
- ✅ **Middleware personalizado** - Logging e error handling

## 📁 Estrutura

```
ProjetoAluguel.Infrastructure/
├── Data/                            # Contexto do banco de dados
│   └── ApplicationDbContext.cs
│
├── Persistence/                     # Persistência e repositórios
│   ├── Repositories/
│   │   ├── UserRepository.cs
│   │   ├── PropertyRepository.cs
│   │   ├── ContractRepository.cs
│   │   └── PaymentRepository.cs
│   ├── UnitOfWork.cs
│   └── Configuration/               # Configurações EF Core
│
├── Services/                        # Serviços de infraestrutura
│   ├── EmailService.cs
│   ├── CacheService.cs
│   └── FileStorageService.cs
│
├── Middleware/                      # Middleware customizado
│   ├── ExceptionHandlingMiddleware.cs
│   └── RequestLoggingMiddleware.cs
│
├── Extensions/                      # Extension methods
│   ├── InfrastructureServiceRegistration.cs
│   └── ServiceRegistrationExtensions.cs
│
├── Configuration/                   # Configuração centralizada
│   └── ServiceConfigurationBuilder.cs
│
└── Migrations/                      # Migrações do banco
```

## 💾 Persistência

### ApplicationDbContext

O `ApplicationDbContext` é o ponto central de acesso ao banco de dados.

```csharp
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Property> Properties { get; set; }
    public DbSet<Contract> Contracts { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Configurações das entidades
        ConfigureUser(modelBuilder);
        ConfigureProperty(modelBuilder);
        ConfigureContract(modelBuilder);
        ConfigurePayment(modelBuilder);
    }
}
```

### Configurações de Entidades

#### User Entity Configuration

```csharp
private void ConfigureUser(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<User>(entity =>
    {
        entity.HasKey(e => e.Id);
        
        entity.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(250);
        
        entity.Property(e => e.Document)
            .IsRequired()
            .HasMaxLength(14);
        
        entity.HasIndex(e => e.Document)
            .IsUnique();
        
        // Owned entity para Contacts
        entity.OwnsMany(u => u.Contacts, contact =>
        {
            contact.WithOwner().HasForeignKey("UserId");
            contact.HasKey("Id");
            contact.Property(c => c.ContactType).IsRequired();
            contact.Property(c => c.ContactValue).IsRequired().HasMaxLength(250);
        });
    });
}
```

#### Property Entity Configuration

```csharp
private void ConfigureProperty(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Property>(entity =>
    {
        entity.HasKey(e => e.Id);
        
        entity.Property(e => e.Description)
            .HasMaxLength(1000);
        
        // Owned entity para Address
        entity.OwnsOne(p => p.Address, address =>
        {
            address.Property(a => a.Street).IsRequired().HasMaxLength(250);
            address.Property(a => a.Number).IsRequired();
            address.Property(a => a.District).IsRequired().HasMaxLength(100);
            address.Property(a => a.City).IsRequired().HasMaxLength(100);
            address.Property(a => a.State).IsRequired().HasMaxLength(50);
            address.Property(a => a.ZipCode).IsRequired().HasMaxLength(10);
        });
        
        // Relacionamento com User (Landlord)
        entity.HasOne<User>()
            .WithMany()
            .HasForeignKey(p => p.LandlordId)
            .OnDelete(DeleteBehavior.Restrict);
    });
}
```

#### Contract Entity Configuration

```csharp
private void ConfigureContract(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Contract>(entity =>
    {
        entity.HasKey(e => e.Id);
        
        entity.Property(e => e.MonthlyRent)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
        
        entity.Property(e => e.DepositAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
        
        // Relacionamentos
        entity.HasOne<Property>()
            .WithMany()
            .HasForeignKey(c => c.PropertyId)
            .OnDelete(DeleteBehavior.Restrict);
        
        entity.HasOne<User>()
            .WithMany()
            .HasForeignKey(c => c.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
    });
}
```

## 📚 Repositórios

Os repositórios implementam as interfaces definidas na camada de Application.

### UserRepository

```csharp
public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User> GetByIdAsync(Guid id)
    {
        return await _context.Users
            .Include(u => u.Contacts)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User> GetByDocumentAsync(string document)
    {
        return await _context.Users
            .Include(u => u.Contacts)
            .FirstOrDefaultAsync(u => u.Document == document);
    }

    public async Task<List<User>> GetByTypeAsync(UserTypeEnum userType)
    {
        return await _context.Users
            .Include(u => u.Contacts)
            .Where(u => u.UserType == userType)
            .ToListAsync();
    }

    public async Task<User> CreateAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User> UpdateAsync(User user)
    {
        user.UpdatedAt = DateTime.UtcNow;
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }
}
```

### PropertyRepository

```csharp
public class PropertyRepository : IPropertyRepository
{
    private readonly ApplicationDbContext _context;

    public PropertyRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Property> GetByIdAsync(Guid id)
    {
        return await _context.Properties
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Property>> GetByLandlordIdAsync(Guid landlordId)
    {
        return await _context.Properties
            .Where(p => p.LandlordId == landlordId)
            .ToListAsync();
    }

    public async Task<Property> GetByContractIdAsync(Guid contractId)
    {
        var contract = await _context.Contracts.FindAsync(contractId);
        if (contract == null)
            return null;

        return await GetByIdAsync(contract.PropertyId);
    }

    public async Task<Property> CreateAsync(Property property)
    {
        _context.Properties.Add(property);
        await _context.SaveChangesAsync();
        return property;
    }

    public async Task<Property> UpdateAsync(Property property)
    {
        property.UpdatedAt = DateTime.UtcNow;
        _context.Properties.Update(property);
        await _context.SaveChangesAsync();
        return property;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var property = await _context.Properties.FindAsync(id);
        if (property == null)
            return false;

        _context.Properties.Remove(property);
        await _context.SaveChangesAsync();
        return true;
    }
}
```

## 🔄 Unit of Work

O padrão **Unit of Work** gerencia transações e coordena múltiplos repositórios.

```csharp
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Users = new UserRepository(_context);
        Properties = new PropertyRepository(_context);
        Contracts = new ContractRepository(_context);
        Payments = new PaymentRepository(_context);
    }

    public IUserRepository Users { get; }
    public IPropertyRepository Properties { get; }
    public IContractRepository Contracts { get; }
    public IPaymentRepository Payments { get; }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
```

### Exemplo de Uso

```csharp
await _unitOfWork.BeginTransactionAsync();
try
{
    // Criar usuário
    var user = await _unitOfWork.Users.CreateAsync(newUser);
    
    // Criar propriedade
    var property = await _unitOfWork.Properties.CreateAsync(newProperty);
    
    // Criar contrato
    var contract = await _unitOfWork.Contracts.CreateAsync(newContract);
    
    // Salvar tudo
    await _unitOfWork.SaveChangesAsync();
    await _unitOfWork.CommitTransactionAsync();
}
catch
{
    await _unitOfWork.RollbackTransactionAsync();
    throw;
}
```

## 🛠️ Serviços

### EmailService

```csharp
public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        try
        {
            _logger.LogInformation("Enviando email para {To} com assunto {Subject}", to, subject);
            
            // Implementar lógica de envio (SendGrid, SMTP, etc.)
            await Task.Delay(100);
            
            _logger.LogInformation("Email enviado com sucesso para {To}", to);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao enviar email para {To}", to);
            throw;
        }
    }
}
```

### CacheService

```csharp
public class CacheService : ICacheService
{
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<CacheService> _logger;

    public CacheService(IMemoryCache memoryCache, ILogger<CacheService> logger)
    {
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        if (_memoryCache.TryGetValue(key, out var cachedValue))
        {
            _logger.LogDebug("Cache hit para chave: {Key}", key);
            return (T?)cachedValue;
        }

        _logger.LogDebug("Cache miss para chave: {Key}", key);
        return default(T?);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
    {
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(30)
        };

        _memoryCache.Set(key, value, options);
        _logger.LogDebug("Cache definido para chave: {Key}", key);
        
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key)
    {
        _memoryCache.Remove(key);
        _logger.LogDebug("Cache removido para chave: {Key}", key);
        
        return Task.CompletedTask;
    }
}
```

### FileStorageService

```csharp
public class FileStorageService : IFileStorageService
{
    private readonly ILogger<FileStorageService> _logger;
    private readonly string _storagePath;

    public FileStorageService(ILogger<FileStorageService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _storagePath = configuration["FileStorage:Path"] ?? "wwwroot/uploads";
        
        if (!Directory.Exists(_storagePath))
        {
            Directory.CreateDirectory(_storagePath);
        }
    }

    public async Task<string> SaveFileAsync(Stream fileStream, string fileName)
    {
        try
        {
            var filePath = Path.Combine(_storagePath, fileName);
            
            using var fileStreamOutput = new FileStream(filePath, FileMode.Create);
            await fileStream.CopyToAsync(fileStreamOutput);
            
            _logger.LogInformation("Arquivo salvo: {FilePath}", filePath);
            return filePath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao salvar arquivo {FileName}", fileName);
            throw;
        }
    }

    public async Task<Stream> GetFileAsync(string fileName)
    {
        var filePath = Path.Combine(_storagePath, fileName);
        
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Arquivo não encontrado: {fileName}");
        }

        return new FileStream(filePath, FileMode.Open, FileAccess.Read);
    }

    public Task<bool> DeleteFileAsync(string fileName)
    {
        try
        {
            var filePath = Path.Combine(_storagePath, fileName);
            
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                _logger.LogInformation("Arquivo deletado: {FilePath}", filePath);
                return Task.FromResult(true);
            }
            
            return Task.FromResult(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao deletar arquivo {FileName}", fileName);
            throw;
        }
    }
}
```

## 🔧 Middleware

### ExceptionHandlingMiddleware

```csharp
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var response = new
        {
            error = new
            {
                message = "An error occurred while processing your request",
                details = exception.Message,
                timestamp = DateTime.UtcNow
            }
        };

        var jsonResponse = JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(jsonResponse);
    }
}
```

### RequestLoggingMiddleware

```csharp
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = Guid.NewGuid().ToString();

        _logger.LogInformation(
            "Request {RequestId} started: {Method} {Path} from {RemoteIpAddress}",
            requestId,
            context.Request.Method,
            context.Request.Path,
            context.Connection.RemoteIpAddress
        );

        context.Items["RequestId"] = requestId;

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            _logger.LogInformation(
                "Request {RequestId} completed: {Method} {Path} with status {StatusCode} in {ElapsedMilliseconds}ms",
                requestId,
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds
            );
        }
    }
}
```

## ⚙️ Configuração

### InfrastructureServiceRegistration

```csharp
public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Configuração do DbContext
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)
            );
        });

        // Registrar Repositórios
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPropertyRepository, PropertyRepository>();
        services.AddScoped<IContractRepository, ContractRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();

        // Registrar Serviços de Infraestrutura
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IFileStorageService, FileStorageService>();
        services.AddScoped<ICacheService, CacheService>();

        // Registrar Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
```

## 🗄️ Migrations

### Criar Migration

```bash
dotnet ef migrations add InitialCreate --project ProjetoAluguel.Infrastructure --startup-project ProjetoAluguel.Controllers
```

### Atualizar Banco de Dados

```bash
dotnet ef database update --project ProjetoAluguel.Infrastructure --startup-project ProjetoAluguel.Controllers
```

### Reverter Migration

```bash
dotnet ef database update PreviousMigrationName --project ProjetoAluguel.Infrastructure --startup-project ProjetoAluguel.Controllers
```

### Remover Última Migration

```bash
dotnet ef migrations remove --project ProjetoAluguel.Infrastructure --startup-project ProjetoAluguel.Controllers
```

## 📊 Connection String

### Development (appsettings.Development.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=ProjetoAluguelDB_Dev;Username=postgres;Password=your_password;Port=5432;"
  }
}
```

### Production (Variáveis de Ambiente)

```bash
export ConnectionStrings__DefaultConnection="Host=prod-server;Database=ProjetoAluguelDB;Username=postgres;Password=secure_password;Port=5432;"
```

## 🔒 Segurança

- ✅ **Parametrização de queries** - EF Core previne SQL Injection
- ✅ **Connection pooling** - Gerenciado automaticamente
- ✅ **Timeout configurável** - Evita queries lentas
- ✅ **Logging sensível desabilitado** - Em produção

## 📈 Performance

- ✅ **AsNoTracking** - Para queries read-only
- ✅ **Índices** - Em campos frequentemente consultados
- ✅ **Eager Loading** - Usa Include para evitar N+1
- ✅ **Async/Await** - Todas operações I/O

---

**Desenvolvido com Entity Framework Core e PostgreSQL**
