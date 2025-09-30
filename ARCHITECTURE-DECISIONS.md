# 🏗️ Decisões de Arquitetura - ProjetoAluguel

Este documento registra as principais decisões arquiteturais do projeto e suas justificativas.

## 📋 Índice

- [Estrutura de Camadas](#estrutura-de-camadas)
- [DTOs vs Commands/Queries](#dtos-vs-commandsqueries)
- [Middleware](#middleware)
- [CQRS](#cqrs)

---

## 🏛️ Estrutura de Camadas

### Decisão

O projeto segue a **Clean Architecture** com 4 camadas principais:

```
┌─────────────────────────────────────┐
│    Controllers (API/Presentation)   │  ← Interface com usuário
├─────────────────────────────────────┤
│         Application (CQRS)          │  ← Casos de uso
├─────────────────────────────────────┤
│    Domain (Entidades e Regras)      │  ← Lógica de negócio
├─────────────────────────────────────┤
│  Infrastructure (DB e Externos)     │  ← Implementações técnicas
└─────────────────────────────────────┘
```

### Justificativa

- ✅ **Separação de responsabilidades** clara
- ✅ **Testabilidade** - Cada camada pode ser testada isoladamente
- ✅ **Manutenibilidade** - Mudanças em uma camada não afetam outras
- ✅ **Escalabilidade** - Fácil adicionar novas features

### Alternativas Consideradas

- ❌ **Arquitetura em 3 camadas tradicional** - Menos flexível
- ❌ **Arquitetura hexagonal pura** - Mais complexa para o escopo

---

## 📦 DTOs vs Commands/Queries

### Decisão

**Commands e Queries ATUAM como DTOs de entrada**. Não criamos DTOs separados para requests.

```csharp
// ✅ FAZEMOS ISSO
[HttpPost]
public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command)
{
    var userId = await _mediator.Send(command);
    return Ok(userId);
}

// ❌ NÃO FAZEMOS ISSO (duplicação desnecessária)
[HttpPost]
public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
{
    var command = new CreateUserCommand 
    { 
        Name = dto.Name, 
        Document = dto.Document 
    };
    var userId = await _mediator.Send(command);
    return Ok(userId);
}
```

### Justificativa

**Por que Commands/Queries são suficientes como DTOs de Request:**

1. ✅ **Elimina duplicação** - Evita criar 2 classes com mesma estrutura
2. ✅ **Menos código** - Menos manutenção
3. ✅ **Validação centralizada** - FluentValidation no Command
4. ✅ **Intenção clara** - O nome do Command já expressa a ação
5. ✅ **CQRS idiomático** - É assim que CQRS é feito

**Quando Commands/Queries SÃO DTOs:**
```csharp
// Command É um DTO
public class CreateUserCommand : ICommand<Guid>
{
    public string Name { get; set; }        // DTO property
    public string Document { get; set; }     // DTO property
    public UserTypeEnum UserType { get; set; } // DTO property
}
```

### E quanto aos Response DTOs?

**Decisão Atual:** Retornamos **entidades de domínio diretamente**

```csharp
[HttpGet("{id}")]
public async Task<IActionResult> GetUserById(Guid id)
{
    var user = await _mediator.Send(new GetUserByIdQuery { Id = id });
    return Ok(user); // ← Retorna Domain.Entities.User
}
```

**Prós:**
- ✅ Simples e direto
- ✅ Menos código
- ✅ Suficiente para MVP/projetos internos

**Contras:**
- ⚠️ Acopla API ao modelo de domínio
- ⚠️ Expõe toda estrutura da entidade
- ⚠️ Dificulta versionamento da API

### Quando Adicionar Response DTOs?

**Cenários que justificam Response DTOs:**

1. **API pública** - Controle fino sobre o contrato
2. **Versionamento** - V1 e V2 com estruturas diferentes
3. **Segurança** - Ocultar campos sensíveis
4. **Performance** - Retornar apenas campos necessários
5. **Compatibilidade** - Cliente espera formato específico

**Como Implementar (Futuro):**

```csharp
// 1. Criar Response DTO
public class UserResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string DocumentMasked { get; set; } // "123.456.***-**"
    public string UserTypeDescription { get; set; } // "Proprietário"
}

// 2. Usar AutoMapper
var user = await _mediator.Send(query);
var response = _mapper.Map<UserResponse>(user);
return Ok(response);
```

### Localização dos DTOs

**Se precisarmos criar Response DTOs no futuro:**

```
ProjetoAluguel.Application/
└── DTOs/
    └── Responses/
        ├── UserResponse.cs
        ├── PropertyResponse.cs
        └── ContractResponse.cs
```

**Por que na Application, não na API?**

1. ✅ Application já conhece o Domain
2. ✅ Mapping pode ser feito nos Handlers
3. ✅ Reutilizável em diferentes apresentações (Web, Mobile, etc.)
4. ✅ Alinhado com Clean Architecture

**Por que NÃO no Domain?**

- ❌ Domain deve ser **puro** - sem conhecimento de apresentação
- ❌ DTOs são conceito de aplicação/apresentação
- ❌ Viola o princípio de Dependency Inversion

---

## 🔧 Middleware

### Decisão

Middleware customizado fica na camada **Infrastructure**, não em Controllers.

```
ProjetoAluguel.Infrastructure/
└── Middleware/
    ├── ExceptionHandlingMiddleware.cs
    └── RequestLoggingMiddleware.cs
```

### Justificativa

**Por que Infrastructure?**

1. ✅ **Middleware é infraestrutura técnica** - Não é lógica de apresentação
2. ✅ **Depende de bibliotecas ASP.NET Core** - Concerns técnicos
3. ✅ **Reutilizável** - Pode ser usado em diferentes tipos de host
4. ✅ **Separação de concerns** - Controllers só orquestram requisições

**Middleware NÃO é:**
- ❌ Lógica de negócio → iria no Domain
- ❌ Caso de uso → iria na Application
- ❌ Endpoint específico → iria em Controllers

**Middleware É:**
- ✅ Cross-cutting concern (logging, errors)
- ✅ Pipeline HTTP
- ✅ Infraestrutura técnica

### Uso no Program.cs

```csharp
// Controllers/Program.cs usa middleware da Infrastructure
app.UseMiddleware<ProjetoAluguel.Infrastructure.Middleware.ExceptionHandlingMiddleware>();
app.UseMiddleware<ProjetoAluguel.Infrastructure.Middleware.RequestLoggingMiddleware>();
```

---

## 🔄 CQRS

### Decisão

Implementar **CQRS** usando **MediatR** para separar leitura (Query) e escrita (Command).

### Justificativa

**Por que CQRS?**

1. ✅ **Separação clara** - Intenções explícitas (ler vs escrever)
2. ✅ **Escalabilidade** - Pode otimizar leitura e escrita separadamente
3. ✅ **Manutenibilidade** - Código mais organizado
4. ✅ **Testabilidade** - Handlers pequenos e focados

**Por que MediatR?**

1. ✅ **Biblioteca madura** - Amplamente usada
2. ✅ **Desacoplamento** - Controllers não conhecem handlers
3. ✅ **Pipeline** - Fácil adicionar behaviors (logging, validation)
4. ✅ **Async/Await** - Suporte nativo

### Exemplo de Fluxo

```
Controller                MediatR              Handler              Repository
    │                        │                    │                      │
    │─── Send(Command) ────>│                    │                      │
    │                        │─── Handle() ────>│                      │
    │                        │                    │─── CreateAsync() ─>│
    │                        │                    │<─── User ──────────│
    │                        │<─── Guid ─────────│                      │
    │<─── CreatedAt ─────────│                    │                      │
```

---

## 📚 Referências

- [Clean Architecture - Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [CQRS - Martin Fowler](https://martinfowler.com/bliki/CQRS.html)
- [MediatR Documentation](https://github.com/jbogard/MediatR)
- [Microsoft Architecture Guide](https://docs.microsoft.com/en-us/dotnet/architecture/)

---

## 🔄 Revisões

| Data | Versão | Mudança | Autor |
|------|--------|---------|-------|
| 2025-01-01 | 1.0 | Documento inicial | Equipe Dev |

---

**Este documento deve ser atualizado sempre que decisões arquiteturais importantes forem tomadas.**
