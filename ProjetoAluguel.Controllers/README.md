# 📕 ProjetoAluguel.Controllers - Camada de API

A camada de **Controllers** (API) é o ponto de entrada da aplicação, expondo endpoints RESTful para consumo externo e orquestrando as requisições através do MediatR.

## 📋 Índice

- [Visão Geral](#visão-geral)
- [Estrutura](#estrutura)
- [Controllers](#controllers)
- [Endpoints](#endpoints)
- [Swagger](#swagger)
- [Configuração](#configuração)
- [Middleware](#middleware)
- [Exemplos](#exemplos)

## 🎯 Visão Geral

Esta camada é responsável por:

- **Expor endpoints REST** - API pública para consumo
- **Validar requisições** - Verificações iniciais
- **Orquestrar através do MediatR** - Delegar para handlers
- **Documentar API** - Swagger/OpenAPI
- **Tratar erros** - Middleware de exceções
- **Logar requisições** - Auditoria e monitoramento

### Características

- ✅ **RESTful API** - Padrões REST bem definidos
- ✅ **Swagger/OpenAPI** - Documentação automática
- ✅ **Middleware customizado** - Logging e error handling
- ✅ **Dependency Injection** - Configuração centralizada
- ✅ **HTTPS** - Comunicação segura
- ✅ **CORS configurado** - Acesso controlado

## 📁 Estrutura

```
ProjetoAluguel.Controllers/
├── Controllers/                     # Controllers da API
│   ├── Base/
│   │   └── BaseController.cs       # Controller base
│   ├── UserController.cs           # Endpoints de usuários
│   ├── ProprietyController.cs      # Endpoints de imóveis
│   └── ContractController.cs       # Endpoints de contratos
│
├── DTOs/                           # Data Transfer Objects (Futuro)
│   ├── Requests/
│   └── Responses/
│
├── Program.cs                       # Configuração da aplicação
├── appsettings.json                # Configurações gerais
├── appsettings.Development.json    # Configurações de desenvolvimento
└── README.md                       # Este arquivo
```

## 🎮 Controllers

### BaseController

Controller base que todos os outros herdam.

```csharp
[ApiController]
[Route("api/[controller]")]
public abstract class BaseController : ControllerBase
{
    protected readonly IMediator _mediator;

    protected BaseController(IMediator mediator)
    {
        _mediator = mediator;
    }
}
```

**Benefícios:**
- Configuração centralizada de rotas
- Acesso ao MediatR em todos os controllers
- Métodos auxiliares compartilhados

### UserController

Gerenciamento de usuários (proprietários e inquilinos).

```csharp
[ApiController]
[Route("api/[controller]")]
public class UserController : BaseController
{
    public UserController(IMediator mediator) : base(mediator) { }

    [HttpGet("getAll")]
    public async Task<IActionResult> GetAllUsers() { }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById(Guid id) { }

    [HttpGet("document/{document}")]
    public async Task<IActionResult> GetUserByDocument(string document) { }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command) { }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserCommand command) { }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(Guid id) { }
}
```

### ProprietyController

Gerenciamento de imóveis.

```csharp
[ApiController]
[Route("api/[controller]")]
public class ProprietyController : BaseController
{
    public ProprietyController(IMediator mediator) : base(mediator) { }

    [HttpPost]
    public async Task<IActionResult> CreateProperty([FromBody] CreatePropertyCommand command) { }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProperty(Guid id) { }

    [HttpGet("landlord/{landlordId}")]
    public async Task<IActionResult> GetPropertiesByLandlord(Guid landlordId) { }

    [HttpGet("contract/{contractId}")]
    public async Task<IActionResult> GetPropertyByContract(Guid contractId) { }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProperty(Guid id, [FromBody] UpdatePropertyCommand command) { }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProperty(Guid id) { }
}
```

### ContractController

Gerenciamento de contratos de aluguel.

```csharp
[ApiController]
[Route("api/[controller]")]
public class ContractController : BaseController
{
    public ContractController(IMediator mediator) : base(mediator) { }

    [HttpPost]
    public async Task<IActionResult> CreateContract([FromBody] CreateContractCommand command) { }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateContractStatus(Guid id, [FromBody] UpdateContractStatusCommand command) { }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetContract(Guid id) { }

    [HttpGet("tenant/{tenantId}/active")]
    public async Task<IActionResult> GetActiveContractsByTenant(Guid tenantId) { }
}
```

## 📡 Endpoints

### 👥 User Endpoints

| Método | Endpoint | Descrição | Request Body | Response |
|--------|----------|-----------|--------------|----------|
| GET | `/api/user/getAll` | Lista todos os usuários | - | `200 OK` Lista de usuários |
| GET | `/api/user/{id}` | Busca usuário por ID | - | `200 OK` Usuário<br>`404 Not Found` |
| GET | `/api/user/document/{document}` | Busca por documento | - | `200 OK` Usuário<br>`404 Not Found` |
| POST | `/api/user` | Cria novo usuário | CreateUserCommand | `201 Created` ID do usuário |
| PUT | `/api/user/{id}` | Atualiza usuário | UpdateUserCommand | `204 No Content`<br>`404 Not Found` |
| DELETE | `/api/user/{id}` | Remove usuário | - | `204 No Content`<br>`404 Not Found` |

#### Exemplos de Request

**POST /api/user**
```json
{
  "name": "João Silva",
  "document": "12345678901",
  "userType": 1
}
```

**PUT /api/user/{id}**
```json
{
  "name": "João Silva Santos",
  "document": "12345678901"
}
```

---

### 🏢 Property Endpoints

| Método | Endpoint | Descrição | Request Body | Response |
|--------|----------|-----------|--------------|----------|
| GET | `/api/propriety/{id}` | Busca imóvel por ID | - | `200 OK` Imóvel<br>`404 Not Found` |
| GET | `/api/propriety/landlord/{landlordId}` | Lista imóveis do proprietário | - | `200 OK` Lista de imóveis |
| GET | `/api/propriety/contract/{contractId}` | Busca imóvel por contrato | - | `200 OK` Imóvel<br>`404 Not Found` |
| POST | `/api/propriety` | Cadastra novo imóvel | CreatePropertyCommand | `201 Created` ID do imóvel |
| PUT | `/api/propriety/{id}` | Atualiza imóvel | UpdatePropertyCommand | `204 No Content`<br>`404 Not Found` |
| DELETE | `/api/propriety/{id}` | Remove imóvel | - | `204 No Content`<br>`404 Not Found` |

#### Exemplos de Request

**POST /api/propriety**
```json
{
  "address": {
    "street": "Rua das Flores",
    "number": "123",
    "district": "Centro",
    "city": "São Paulo",
    "state": "SP",
    "zipCode": "01234-567",
    "complement": "Apto 45"
  },
  "description": "Apartamento 2 quartos com garagem",
  "imagesUrl": [
    "https://example.com/image1.jpg",
    "https://example.com/image2.jpg"
  ],
  "landlordId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

---

### 📝 Contract Endpoints

| Método | Endpoint | Descrição | Request Body | Response |
|--------|----------|-----------|--------------|----------|
| GET | `/api/contract/{id}` | Busca contrato por ID | - | `200 OK` Contrato<br>`404 Not Found` |
| GET | `/api/contract/tenant/{tenantId}/active` | Lista contratos ativos do inquilino | - | `200 OK` Lista de contratos |
| POST | `/api/contract` | Cria novo contrato | CreateContractCommand | `201 Created` ID do contrato |
| PUT | `/api/contract/{id}/status` | Atualiza status do contrato | UpdateContractStatusCommand | `204 No Content`<br>`404 Not Found` |
| DELETE | `/api/contract/{id}` | Cancela contrato | - | `204 No Content`<br>`404 Not Found` |

#### Exemplos de Request

**POST /api/contract**
```json
{
  "propertyId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "tenantId": "7ca85f64-5717-4562-b3fc-2c963f66afa9",
  "startDate": "2025-01-01T00:00:00Z",
  "contractTime": 12,
  "monthlyRent": 1500.00,
  "depositAmount": 3000.00
}
```

**PUT /api/contract/{id}/status**
```json
{
  "isActive": false
}
```

## 📚 Swagger

### Configuração

```csharp
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "Projeto Aluguel API", 
        Version = "v1",
        Description = "API para gestão de aluguéis com arquitetura CQRS",
        Contact = new OpenApiContact
        {
            Name = "Equipe de Desenvolvimento",
            Email = "dev@projetoaluguel.com"
        }
    });
});
```

### Acesso

- **URL Local**: `https://localhost:7000` ou `http://localhost:5139`
- **Swagger UI**: Na raiz (`/`) em ambiente de desenvolvimento
- **JSON**: `/swagger/v1/swagger.json`

### Exemplos de Uso no Swagger

1. **Expandir endpoint**
2. **Clicar em "Try it out"**
3. **Preencher parâmetros**
4. **Clicar em "Execute"**
5. **Ver resposta**

## ⚙️ Configuração

### Program.cs

```csharp
using ProjetoAluguel.Infrastructure.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Configure all services using the centralized configuration
builder.Services.ConfigureServices(builder.Configuration);

// Add controllers
builder.Services.AddControllers();

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "Projeto Aluguel API", 
        Version = "v1",
        Description = "API para gestão de aluguéis com arquitetura CQRS"
    });
});

var app = builder.Build();

// Configure middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Projeto Aluguel API v1");
        c.RoutePrefix = string.Empty; // Swagger na raiz
    });
}

// Custom middleware
app.UseMiddleware<ProjetoAluguel.Infrastructure.Middleware.ExceptionHandlingMiddleware>();
app.UseMiddleware<ProjetoAluguel.Infrastructure.Middleware.RequestLoggingMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=ProjetoAluguelDB;Username=postgres;Password=your_password;Port=5432;"
  },
  "FileStorage": {
    "Path": "wwwroot/uploads",
    "MaxFileSize": 10485760,
    "AllowedExtensions": [".jpg", ".jpeg", ".png", ".pdf", ".doc", ".docx"]
  },
  "Email": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SmtpUsername": "your_email@gmail.com",
    "SmtpPassword": "your_app_password"
  },
  "Cache": {
    "DefaultExpirationMinutes": 30,
    "MaxSize": 100
  },
  "EnableSensitiveDataLogging": false,
  "EnableDetailedErrors": false,
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore.Database.Command": "Information",
      "ProjetoAluguel": "Debug"
    }
  },
  "AllowedHosts": "*"
}
```

## 🔧 Middleware

### Ordem de Execução

```
Request
   │
   ├──> ExceptionHandlingMiddleware (trata erros globais)
   │
   ├──> RequestLoggingMiddleware (loga requisições)
   │
   ├──> UseHttpsRedirection (redireciona para HTTPS)
   │
   ├──> UseAuthorization (autorização)
   │
   └──> Controller (processa requisição)
```

## 📊 Códigos de Status HTTP

### Sucesso (2xx)

- `200 OK` - Requisição bem-sucedida
- `201 Created` - Recurso criado com sucesso
- `204 No Content` - Sucesso sem corpo de resposta

### Erro do Cliente (4xx)

- `400 Bad Request` - Requisição inválida
- `401 Unauthorized` - Não autenticado
- `403 Forbidden` - Não autorizado
- `404 Not Found` - Recurso não encontrado
- `409 Conflict` - Conflito (ex: documento duplicado)

### Erro do Servidor (5xx)

- `500 Internal Server Error` - Erro interno do servidor

## 🎯 Exemplos Completos

### Criar Usuário e Imóvel

```bash
# 1. Criar usuário proprietário
curl -X POST https://localhost:7000/api/user \
  -H "Content-Type: application/json" \
  -d '{
    "name": "João Silva",
    "document": "12345678901",
    "userType": 1
  }'

# Response: "3fa85f64-5717-4562-b3fc-2c963f66afa6"

# 2. Criar imóvel
curl -X POST https://localhost:7000/api/propriety \
  -H "Content-Type: application/json" \
  -d '{
    "address": {
      "street": "Rua das Flores",
      "number": "123",
      "district": "Centro",
      "city": "São Paulo",
      "state": "SP",
      "zipCode": "01234-567"
    },
    "description": "Apartamento 2 quartos",
    "landlordId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
  }'

# Response: "7da85f64-5717-4562-b3fc-2c963f66afa8"
```

### Buscar Dados

```bash
# Buscar usuário por ID
curl -X GET https://localhost:7000/api/user/3fa85f64-5717-4562-b3fc-2c963f66afa6

# Buscar imóveis de um proprietário
curl -X GET https://localhost:7000/api/propriety/landlord/3fa85f64-5717-4562-b3fc-2c963f66afa6
```

## 🚀 Executando a Aplicação

### Desenvolvimento

```bash
# Executar com hot reload
dotnet watch run --project ProjetoAluguel.Controllers

# Ou simplesmente
dotnet run --project ProjetoAluguel.Controllers
```

### Produção

```bash
# Build
dotnet build -c Release

# Publish
dotnet publish -c Release -o ./publish

# Run
dotnet ./publish/ProjetoAluguel.Controllers.dll
```

### Docker (Futuro)

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProjetoAluguel.Controllers.dll"]
```

## 🔒 Segurança

### Implementado

- ✅ **HTTPS** - Comunicação criptografada
- ✅ **Exception Handling** - Erros não expostos ao cliente
- ✅ **Logging** - Auditoria de requisições
- ✅ **Validação de entrada** - Proteção contra dados inválidos

### A Implementar

- ⚠️ **JWT Authentication** - Autenticação baseada em tokens
- ⚠️ **Authorization** - Controle de acesso por roles
- ⚠️ **Rate Limiting** - Proteção contra abuso
- ⚠️ **CORS** - Controle de origens permitidas
- ⚠️ **API Key** - Autenticação por chave de API

## 📈 Monitoramento

### Logs

Os logs são gerados automaticamente pelo middleware:

```
info: ProjetoAluguel.Infrastructure.Middleware.RequestLoggingMiddleware[0]
      Request 123e4567-e89b-12d3-a456-426614174000 started: POST /api/user from 127.0.0.1

info: ProjetoAluguel.Infrastructure.Middleware.RequestLoggingMiddleware[0]
      Request 123e4567-e89b-12d3-a456-426614174000 completed: POST /api/user with status 201 in 125ms
```

### Métricas (Futuro)

- Tempo médio de resposta
- Taxa de sucesso/erro
- Endpoints mais utilizados
- Uso de recursos

## 🎯 Boas Práticas

1. **RESTful** - Seguir convenções REST
2. **Versionamento** - API versionada (v1, v2)
3. **Documentação** - Swagger sempre atualizado
4. **Validação** - Validar dados de entrada
5. **Erros claros** - Mensagens de erro descritivas
6. **Async/Await** - Operações assíncronas
7. **Logging** - Logar requisições importantes
8. **HTTPS** - Sempre em produção

---

**API desenvolvida com ASP.NET Core 8.0**
