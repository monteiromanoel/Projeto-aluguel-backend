# 📘 ProjetoAluguel.Domain - Camada de Domínio

A camada de **Domain** (Domínio) é o coração da aplicação, contendo toda a lógica de negócio e as regras fundamentais do sistema de gestão de aluguéis.

## 📋 Índice

- [Visão Geral](#visão-geral)
- [Estrutura](#estrutura)
- [Entidades](#entidades)
- [Value Objects](#value-objects)
- [Enumerações](#enumerações)
- [Regras de Negócio](#regras-de-negócio)
- [Princípios](#princípios)

## 🎯 Visão Geral

A camada de domínio é **independente** de qualquer tecnologia externa e contém:

- **Entidades** - Objetos com identidade única e ciclo de vida
- **Value Objects** - Objetos imutáveis sem identidade própria
- **Enumerações** - Conjuntos de valores constantes
- **Domain Events** - Eventos que ocorrem no domínio (futuro)
- **Exceções de Domínio** - Erros específicos do negócio (futuro)

### Características

- ✅ **Sem dependências externas** - Não depende de frameworks ou bibliotecas
- ✅ **Regras de negócio centralizadas** - Toda a lógica está aqui
- ✅ **Testável** - Fácil de testar sem infraestrutura
- ✅ **Reutilizável** - Pode ser usado em diferentes contextos

## 📁 Estrutura

```
ProjetoAluguel.Domain/
├── Entities/                    # Entidades do domínio
│   ├── User.cs                 # Usuário (Proprietário/Inquilino)
│   ├── Property.cs             # Imóvel
│   ├── Contract.cs             # Contrato de aluguel
│   └── Payment.cs              # Pagamento
├── ValueObjects/               # Objetos de valor
│   ├── Address.cs              # Endereço
│   └── Contact.cs              # Contato
├── Enums/                      # Enumerações
│   ├── UserTypeEnum.cs         # Tipo de usuário
│   └── ContactTypeEnum.cs      # Tipo de contato
├── Events/                     # Eventos de domínio (futuro)
├── Exceptions/                 # Exceções de domínio (futuro)
└── Services/                   # Serviços de domínio (futuro)
```

## 🏛️ Entidades

### User (Usuário)

Representa um usuário do sistema, que pode ser um **proprietário** (landlord) ou **inquilino** (tenant).

```csharp
public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Document { get; set; }
    public UserTypeEnum UserType { get; set; }
    public List<Contact> Contacts { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

**Propriedades:**
- `Id` - Identificador único (GUID)
- `Name` - Nome completo do usuário
- `Document` - CPF/CNPJ
- `UserType` - Tipo (Proprietário ou Inquilino)
- `Contacts` - Lista de contatos (Email, Telefone)
- `CreatedAt` - Data de criação
- `UpdatedAt` - Data da última atualização

**Regras de Negócio:**
- O documento deve ser único no sistema
- O nome é obrigatório
- Cada usuário pode ter múltiplos contatos

---

### Property (Imóvel)

Representa um imóvel disponível para aluguel.

```csharp
public class Property
{
    public Guid Id { get; set; }
    public Address Address { get; set; }
    public string Description { get; set; }
    public List<string> ImagesUrl { get; set; }
    public Guid LandlordId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

**Propriedades:**
- `Id` - Identificador único
- `Address` - Endereço completo (Value Object)
- `Description` - Descrição do imóvel
- `ImagesUrl` - URLs das imagens
- `LandlordId` - Proprietário do imóvel
- `CreatedAt` - Data de cadastro
- `UpdatedAt` - Data da última atualização

**Regras de Negócio:**
- Um imóvel pertence a apenas um proprietário
- O endereço é obrigatório
- Pode ter múltiplas imagens

---

### Contract (Contrato)

Representa um contrato de aluguel entre proprietário e inquilino.

```csharp
public class Contract
{
    public Guid Id { get; set; }
    public Guid PropertyId { get; set; }
    public Guid TenantId { get; set; }
    public DateTime StartDate { get; set; }
    public int ContractTime { get; set; }
    public decimal MonthlyRent { get; set; }
    public decimal DepositAmount { get; set; }
    public bool IsActive { get; set; }
    public int Version { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

**Propriedades:**
- `PropertyId` - Imóvel alugado
- `TenantId` - Inquilino
- `StartDate` - Data de início
- `ContractTime` - Duração em meses
- `MonthlyRent` - Valor do aluguel mensal
- `DepositAmount` - Valor da caução
- `IsActive` - Contrato ativo/inativo
- `Version` - Versão do contrato (para renovações)

**Regras de Negócio:**
- Um contrato vincula um imóvel a um inquilino
- O valor do aluguel deve ser positivo
- Suporta versionamento para renovações
- Apenas um contrato ativo por imóvel

---

### Payment (Pagamento)

Representa um pagamento de aluguel.

```csharp
public class Payment
{
    public Guid Id { get; set; }
    public Guid ContractId { get; set; }
    public Guid TenantId { get; set; }
    public DateTime? PaymentDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Amount { get; set; }
    public decimal? LateFee { get; set; }
    public bool IsPaid { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

**Propriedades:**
- `ContractId` - Contrato relacionado
- `TenantId` - Inquilino responsável
- `PaymentDate` - Data do pagamento (null se não pago)
- `DueDate` - Data de vencimento
- `Amount` - Valor do pagamento
- `LateFee` - Multa por atraso
- `IsPaid` - Status do pagamento

**Regras de Negócio:**
- Pagamentos são gerados automaticamente pelo contrato
- Multa é calculada após o vencimento
- Um pagamento pertence a um único contrato

## 💎 Value Objects

### Address (Endereço)

Objeto de valor representando um endereço completo.

```csharp
public class Address
{
    public string Street { get; set; }
    public string Number { get; set; }
    public string District { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string ZipCode { get; set; }
    public string Complement { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

**Características:**
- Rua, número, bairro, cidade, estado e CEP são obrigatórios
- Complemento é opcional
- Imutável (não deve ser alterado após criação)

---

### Contact (Contato)

Objeto de valor representando um meio de contato.

```csharp
public class Contact
{
    public Guid Id { get; set; }
    public ContactTypeEnum ContactType { get; set; }
    public string ContactValue { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

**Tipos de Contato:**
- Email
- Telefone
- Celular

## 📊 Enumerações

### UserTypeEnum

Define os tipos de usuário no sistema.

```csharp
public enum UserTypeEnum
{
    Landlord = 1,    // Proprietário
    Tenant = 2       // Inquilino
}
```

---

### ContactTypeEnum

Define os tipos de contato disponíveis.

```csharp
public enum ContactTypeEnum
{
    Email = 1,
    Phone = 2,
    Mobile = 3
}
```

## 📐 Regras de Negócio

### Usuários

1. **Unicidade de Documento**
   - Cada documento (CPF/CNPJ) deve ser único no sistema

2. **Tipos de Usuário**
   - Um usuário pode ser Proprietário OU Inquilino
   - Um usuário pode ter múltiplos contatos

3. **Validação de Dados**
   - Nome é obrigatório e deve ter no mínimo 3 caracteres
   - Documento deve ser válido (CPF ou CNPJ)

### Imóveis

1. **Propriedade**
   - Cada imóvel pertence a um único proprietário
   - Um proprietário pode ter múltiplos imóveis

2. **Disponibilidade**
   - Um imóvel só pode ter um contrato ativo por vez

3. **Dados Obrigatórios**
   - Endereço completo é obrigatório
   - Proprietário deve existir no sistema

### Contratos

1. **Exclusividade**
   - Um imóvel só pode ter um contrato ativo
   - Um inquilino pode ter múltiplos contratos ativos

2. **Duração**
   - A duração mínima de um contrato é 1 mês
   - Contratos podem ser renovados (nova versão)

3. **Valores**
   - Valor do aluguel deve ser positivo
   - Caução é opcional

4. **Versionamento**
   - Renovações criam nova versão do contrato
   - Histórico de versões é mantido

### Pagamentos

1. **Geração Automática**
   - Pagamentos são gerados ao criar/renovar contrato
   - Um pagamento por mês de contrato

2. **Multa**
   - Multa é aplicada após a data de vencimento
   - Cálculo: 2% do valor + 0,033% por dia de atraso

3. **Baixa**
   - Pagamento só pode ser marcado como pago uma vez
   - Data de pagamento é registrada

## 🎯 Princípios

### 1. Independência de Infraestrutura

A camada de domínio **NÃO** deve:
- ❌ Referenciar Entity Framework
- ❌ Referenciar bibliotecas de terceiros
- ❌ Conhecer detalhes de persistência
- ❌ Depender de frameworks web

### 2. Encapsulamento

- Toda lógica de negócio está nas entidades
- Validações são feitas no domínio
- Estado interno é protegido

### 3. Rich Domain Model

- Entidades não são apenas "sacos de dados"
- Comportamentos estão nas próprias entidades
- Regras de negócio são explícitas

### 4. Ubiquitous Language

- Termos refletem o vocabulário do negócio
- Nomes são autoexplicativos
- Conceitos do domínio são claros

## 🧪 Exemplo de Uso

```csharp
// Criar usuário proprietário
var landlord = new User
{
    Id = Guid.NewGuid(),
    Name = "João Silva",
    Document = "12345678901",
    UserType = UserTypeEnum.Landlord,
    Contacts = new List<Contact>
    {
        new Contact
        {
            ContactType = ContactTypeEnum.Email,
            ContactValue = "joao@email.com"
        }
    }
};

// Criar imóvel
var property = new Property
{
    Id = Guid.NewGuid(),
    LandlordId = landlord.Id,
    Description = "Apartamento 2 quartos",
    Address = new Address
    {
        Street = "Rua das Flores",
        Number = "123",
        District = "Centro",
        City = "São Paulo",
        State = "SP",
        ZipCode = "01234-567"
    }
};

// Criar contrato
var contract = new Contract
{
    Id = Guid.NewGuid(),
    PropertyId = property.Id,
    TenantId = tenantId,
    StartDate = DateTime.UtcNow,
    ContractTime = 12, // 12 meses
    MonthlyRent = 1500.00m,
    DepositAmount = 3000.00m,
    IsActive = true,
    Version = 1
};
```

## 🔄 Evolução Futura

### Domain Events (Planejado)

```csharp
// Eventos que podem ser implementados
- ContractCreatedEvent
- PaymentReceivedEvent
- ContractExpiredEvent
- PropertyRentedEvent
```

### Domain Services (Planejado)

```csharp
// Serviços de domínio para lógica complexa
- ContractRenewalService
- LateFeeCalculationService
- PropertyAvailabilityService
```

### Specifications (Planejado)

```csharp
// Especificações para queries complexas
- ActiveContractsSpecification
- OverduePaymentsSpecification
```

---

**Desenvolvido seguindo os princípios de Domain-Driven Design (DDD)**
