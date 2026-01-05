# 📋 Guia de Validação - FluentValidation

Este documento explica como implementar validações no projeto usando **FluentValidation** integrado com **MediatR**.

## 📚 Índice

- [Visão Geral](#visão-geral)
- [Arquitetura de Validação](#arquitetura-de-validação)
- [Como Criar um Novo Validator](#como-criar-um-novo-validator)
- [Exemplos Práticos](#exemplos-práticos)
- [Validação Condicional](#validação-condicional)
- [Validações Complexas](#validações-complexas)
- [Validators Aninhados](#validators-aninhados)
- [Boas Práticas](#boas-práticas)
- [Testando Validators](#testando-validators)
- [Tratamento de Erros](#tratamento-de-erros)

---

## 🎯 Visão Geral

O projeto utiliza **FluentValidation** para validações de entrada, integrado ao pipeline do **MediatR** através de um `ValidationBehavior`. Isso garante que:

- ✅ Todas as validações são executadas automaticamente antes dos handlers
- ✅ Mensagens de erro consistentes e padronizadas
- ✅ Separação clara entre validação e lógica de negócio
- ✅ Validações reutilizáveis e testáveis

### Fluxo de Validação

```
Controller → MediatR → ValidationBehavior → Validator → Handler
                                      ↓ (se inválido)
                              ValidationException → 400 Bad Request
```

---

## 🏗️ Arquitetura de Validação

### Estrutura de Pastas

```
ProjetoAluguel.Application/
├── Validators/
│   ├── User/
│   │   └── CreateUserCommandValidator.cs
│   ├── Address/
│   │   └── CreateAddressDtoValidator.cs
│   └── README.md (este arquivo)
├── Behaviors/
│   └── ValidationBehavior.cs
└── Commands/
    └── User/
        └── CreateUserCommand.cs
```

### Componentes Principais

1. **ValidationBehavior**: Intercepta requests do MediatR e executa validators
2. **Validators**: Classes que herdam de `AbstractValidator<T>`
3. **Commands/Queries**: Classes que representam ações do sistema

---

## 🚀 Como Criar um Novo Validator

### Passo 1: Identificar o Tipo a Ser Validado

Normalmente, você criará validators para:
- **Commands** (ex: `CreateUserCommand`)
- **Queries** (ex: `GetUserByIdQuery`)
- **DTOs aninhados** (ex: `CreateAddressDto`)

### Passo 2: Criar a Classe Validator

```csharp
using FluentValidation;
using ProjetoAluguel.Application.Commands.User;

namespace ProjetoAluguel.Application.Validators.User
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            // Regras de validação aqui
        }
    }
}
```

### Passo 3: Implementar Regras de Validação

```csharp
public CreateUserCommandValidator()
{
    RuleFor(x => x.CreateUserDTO.Name)
        .NotEmpty().WithMessage("O campo Name é obrigatório.")
        .MaximumLength(200).WithMessage("O campo Name deve ter no máximo 200 caracteres.");

    RuleFor(x => x.CreateUserDTO.Document)
        .NotEmpty().WithMessage("O campo Document é obrigatório.")
        .Matches(@"^\d{11}$|^\d{14}$").WithMessage("Documento deve ser CPF (11 dígitos) ou CNPJ (14 dígitos).");
}
```

### Passo 4: Registrar o Validator

✅ **O validator é registrado automaticamente!**

O `ValidationBehavior` descobre validators automaticamente através do `AddValidatorsFromAssembly` no `ApplicationServiceRegistration.cs`.

---

## 💡 Exemplos Práticos

### Exemplo 1: Validação Básica

```csharp
public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("O campo Name é obrigatório.")
            .MinimumLength(3).WithMessage("O campo Name deve ter no mínimo 3 caracteres.")
            .MaximumLength(200).WithMessage("O campo Name deve ter no máximo 200 caracteres.");

        RuleFor(x => x.Document)
            .NotEmpty().WithMessage("O campo Document é obrigatório.")
            .Length(11, 14).WithMessage("Documento deve ter entre 11 e 14 caracteres.");
    }
}
```

### Exemplo 2: Validação com Expressões Regulares

```csharp
public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.CreateUserDTO.Email)
            .NotEmpty().WithMessage("O campo Email é obrigatório.")
            .EmailAddress().WithMessage("O campo Email deve ser um endereço de email válido.");

        RuleFor(x => x.CreateUserDTO.Phone)
            .Matches(@"^\(\d{2}\)\s?\d{4,5}-\d{4}$")
            .WithMessage("O telefone deve estar no formato (XX) XXXX-XXXX ou (XX) XXXXX-XXXX.");
    }
}
```

### Exemplo 3: Validação com Métodos Customizados

```csharp
public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.CreateUserDTO.Document)
            .Must(BeValidCPFOrCNPJ)
            .WithMessage("CPF ou CNPJ inválido.");

        RuleFor(x => x.CreateUserDTO.BirthDate)
            .Must(BeValidAge)
            .WithMessage("A data de nascimento deve indicar idade entre 18 e 120 anos.");
    }

    private bool BeValidCPFOrCNPJ(string document)
    {
        // Lógica de validação de CPF/CNPJ
        if (string.IsNullOrWhiteSpace(document))
            return false;

        document = document.Replace(".", "").Replace("-", "").Replace("/", "");

        return document.Length == 11 || document.Length == 14;
    }

    private bool BeValidAge(DateTime? birthDate)
    {
        if (!birthDate.HasValue)
            return false;

        var age = DateTime.Today.Year - birthDate.Value.Year;
        if (birthDate.Value.Date > DateTime.Today.AddYears(-age))
            age--;

        return age >= 18 && age <= 120;
    }
}
```

---

## 🔀 Validação Condicional

### Usando `When()` para Validações Condicionais

```csharp
public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        // Validação base sempre executada
        RuleFor(x => x.CreateUserDTO.Name)
            .NotEmpty().WithMessage("O campo Name é obrigatório.");

        // Validação condicional: apenas quando UserType é Landlord
        When(x => x.CreateUserDTO.UserType == UserTypeEnum.Landlord, () =>
        {
            RuleFor(x => x.CreateUserDTO.LandlordAddress)
                .NotNull().WithMessage("O campo LandlordAddress é obrigatório para usuários do tipo Landlord.")
                .SetValidator(new CreateAddressDtoValidator());
        });

        // Outra condição: apenas quando UserType é Tenant
        When(x => x.CreateUserDTO.UserType == UserTypeEnum.Tenant, () =>
        {
            // Validações específicas para Tenant
            RuleFor(x => x.CreateUserDTO.Contacts)
                .NotEmpty().WithMessage("Tenants devem ter pelo menos um contato.");
        });
    }
}
```

### Usando `Unless()` (oposto de When)

```csharp
RuleFor(x => x.CreateUserDTO.Password)
    .NotEmpty().WithMessage("Senha é obrigatória.")
    .Unless(x => x.CreateUserDTO.UserType == UserTypeEnum.Tenant);
```

### Validação Condicional com Múltiplas Condições

```csharp
When(x => x.CreateUserDTO.UserType == UserTypeEnum.Landlord && 
          x.CreateUserDTO.LandlordAddress != null, () =>
{
    RuleFor(x => x.CreateUserDTO.LandlordAddress)
        .SetValidator(new CreateAddressDtoValidator());
});
```

---

## 🎯 Validações Complexas

### Validação de Collections

```csharp
RuleFor(x => x.Contacts)
    .NotEmpty().WithMessage("Deve ter pelo menos um contato.")
    .Must(contacts => contacts.Length <= 5)
    .WithMessage("Não é permitido mais de 5 contatos.");

RuleForEach(x => x.Contacts)
    .SetValidator(new CreateContactDtoValidator());
```

### Validação com Valores Comparados

```csharp
RuleFor(x => x.EndDate)
    .GreaterThan(x => x.StartDate)
    .WithMessage("A data de término deve ser posterior à data de início.");

RuleFor(x => x.Password)
    .Equal(x => x.ConfirmPassword)
    .WithMessage("As senhas não coincidem.");
```

### Validação com Valores de Enum

```csharp
RuleFor(x => x.UserType)
    .IsInEnum().WithMessage("O campo UserType deve ser um valor válido do enum.");

RuleFor(x => x.UserType)
    .Must(BeValidUserType)
    .WithMessage("Tipo de usuário inválido.");

private bool BeValidUserType(UserTypeEnum userType)
{
    return Enum.IsDefined(typeof(UserTypeEnum), userType);
}
```

---

## 🔗 Validators Aninhados

### Usando SetValidator para DTOs Aninhados

```csharp
public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.CreateUserDTO)
            .NotNull().WithMessage("CreateUserDTO é obrigatório.");

        When(x => x.CreateUserDTO != null, () =>
        {
            // Validar propriedades do DTO
            RuleFor(x => x.CreateUserDTO.Name)
                .NotEmpty().WithMessage("O campo Name é obrigatório.");

            // Validar DTO aninhado (endereço)
            RuleFor(x => x.CreateUserDTO.LandlordAddress)
                .SetValidator(new CreateAddressDtoValidator())
                .When(x => x.CreateUserDTO.LandlordAddress != null);
        });
    }
}
```

### Validator para DTO Aninhado

```csharp
public class CreateAddressDtoValidator : AbstractValidator<CreateAddressDto>
{
    public CreateAddressDtoValidator()
    {
        RuleFor(x => x.Street)
            .NotEmpty().WithMessage("O campo Street é obrigatório.")
            .MaximumLength(200).WithMessage("O campo Street deve ter no máximo 200 caracteres.");

        RuleFor(x => x.Number)
            .GreaterThan(0).WithMessage("O campo Number deve ser maior que zero.");

        RuleFor(x => x.ZipCode)
            .NotEmpty().WithMessage("O campo ZipCode é obrigatório.")
            .Matches(@"^\d{5}-?\d{3}$")
            .WithMessage("CEP deve estar no formato 00000-000 ou 00000000.");
    }
}
```

---

## ✅ Boas Práticas

### 1. Organização

- ✅ Crie validators na pasta `Validators/[Tipo]/`
- ✅ Use nomes descritivos: `CreateUserCommandValidator`
- ✅ Mantenha um validator por classe quando possível

### 2. Mensagens de Erro

- ✅ Use mensagens claras e específicas em português
- ✅ Evite mensagens genéricas como "Campo inválido"
- ✅ Inclua valores esperados quando relevante

```csharp
// ❌ Ruim
RuleFor(x => x.Age).GreaterThan(0).WithMessage("Inválido");

// ✅ Bom
RuleFor(x => x.Age)
    .GreaterThan(0)
    .WithMessage("A idade deve ser maior que zero.");

// ✅ Melhor ainda
RuleFor(x => x.Age)
    .GreaterThan(0)
    .LessThanOrEqualTo(120)
    .WithMessage("A idade deve estar entre 1 e 120 anos.");
```

### 3. Performance

- ✅ Validações devem ser rápidas (evite chamadas de banco no validator)
- ✅ Use validações assíncronas apenas quando necessário
- ✅ Validações de banco devem ir para os handlers, não validators

### 4. Reutilização

- ✅ Crie validators para DTOs reutilizáveis
- ✅ Use `SetValidator()` para composição
- ✅ Extraia validações comuns para métodos auxiliares

```csharp
// Validator reutilizável
public class CreateContactDtoValidator : AbstractValidator<CreateContactDto>
{
    public CreateContactDtoValidator()
    {
        RuleFor(x => x.ContactType)
            .IsInEnum().WithMessage("Tipo de contato inválido.");

        RuleFor(x => x.ContactValue)
            .NotEmpty().WithMessage("O valor do contato é obrigatório.");
    }
}

// Usado em múltiplos lugares
RuleForEach(x => x.Contacts)
    .SetValidator(new CreateContactDtoValidator());
```

### 5. Validações de Negócio vs Validações de Entrada

- ✅ **Validators**: Validam formato, tipos, obrigatoriedade
- ❌ **Validators**: NÃO devem validar regras de negócio complexas
- ✅ **Handlers**: Validam regras de negócio (ex: "email já existe?")

```csharp
// ✅ Correto no Validator
RuleFor(x => x.Email)
    .EmailAddress()
    .WithMessage("Email inválido.");

// ❌ Errado no Validator (deve ir para o Handler)
RuleFor(x => x.Email)
    .MustAsync(async (email, cancellation) => 
    {
        // Chamada de banco - NÃO FAÇA ISSO!
        var exists = await _userRepository.EmailExists(email);
        return !exists;
    })
    .WithMessage("Email já cadastrado.");
```

---

## 🧪 Testando Validators

### Exemplo de Teste Unitário

```csharp
using FluentValidation.TestHelper;
using Xunit;

public class CreateUserCommandValidatorTests
{
    private readonly CreateUserCommandValidator _validator;

    public CreateUserCommandValidatorTests()
    {
        _validator = new CreateUserCommandValidator();
    }

    [Fact]
    public void Should_Have_Error_When_Name_Is_Empty()
    {
        // Arrange
        var command = new CreateUserCommand(new CreateUserDTO
        {
            Name = "",
            Document = "12345678901",
            UserType = UserTypeEnum.Tenant
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.CreateUserDTO.Name)
            .WithErrorMessage("O campo Name é obrigatório.");
    }

    [Fact]
    public void Should_Not_Have_Error_When_Name_Is_Valid()
    {
        // Arrange
        var command = new CreateUserCommand(new CreateUserDTO
        {
            Name = "João Silva",
            Document = "12345678901",
            UserType = UserTypeEnum.Tenant
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.CreateUserDTO.Name);
    }

    [Fact]
    public void Should_Have_Error_When_LandlordAddress_Is_Null_For_Landlord()
    {
        // Arrange
        var command = new CreateUserCommand(new CreateUserDTO
        {
            Name = "João Silva",
            Document = "12345678901",
            UserType = UserTypeEnum.Landlord,
            LandlordAddress = null
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.CreateUserDTO.LandlordAddress)
            .WithErrorMessage("O campo LandlordAddress é obrigatório para usuários do tipo Landlord.");
    }

    [Fact]
    public void Should_Not_Have_Error_When_LandlordAddress_Is_Null_For_Tenant()
    {
        // Arrange
        var command = new CreateUserCommand(new CreateUserDTO
        {
            Name = "João Silva",
            Document = "12345678901",
            UserType = UserTypeEnum.Tenant,
            LandlordAddress = null
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.CreateUserDTO.LandlordAddress);
    }
}
```

### Instalando Pacote de Testes

```xml
<PackageReference Include="FluentValidation.TestHelper" Version="11.8.1" />
```

---

## 🚨 Tratamento de Erros

### Formato de Resposta de Erro

Quando uma validação falha, o `ExceptionHandlingMiddleware` retorna:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "CreateUserDTO.Name": [
      "O campo Name é obrigatório."
    ],
    "CreateUserDTO.Document": [
      "O campo Document é obrigatório.",
      "Documento inválido."
    ],
    "CreateUserDTO.LandlordAddress.Street": [
      "O campo Street é obrigatório."
    ]
  },
  "traceId": "00-c0ce8620ba35e04a84bd930d0c46bbb9-b8b7138e0992a0f2-00"
}
```

### Customizando Nomes de Propriedades

```csharp
RuleFor(x => x.CreateUserDTO.Name)
    .NotEmpty()
    .WithName("Nome"); // Aparece como "Nome" no erro, não "CreateUserDTO.Name"
```

---

## 📖 Referências Úteis

### Regras Comuns do FluentValidation

| Regra | Descrição | Exemplo |
|-------|-----------|---------|
| `NotEmpty()` | Campo não pode ser vazio/null | `RuleFor(x => x.Name).NotEmpty()` |
| `NotNull()` | Campo não pode ser null | `RuleFor(x => x.Address).NotNull()` |
| `EmailAddress()` | Valida formato de email | `RuleFor(x => x.Email).EmailAddress()` |
| `MinimumLength(n)` | Tamanho mínimo | `RuleFor(x => x.Name).MinimumLength(3)` |
| `MaximumLength(n)` | Tamanho máximo | `RuleFor(x => x.Name).MaximumLength(200)` |
| `Length(min, max)` | Tamanho entre min e max | `RuleFor(x => x.Code).Length(5, 10)` |
| `GreaterThan(value)` | Maior que | `RuleFor(x => x.Age).GreaterThan(0)` |
| `LessThan(value)` | Menor que | `RuleFor(x => x.Age).LessThan(120)` |
| `InclusiveBetween(min, max)` | Entre (inclusivo) | `RuleFor(x => x.Score).InclusiveBetween(0, 100)` |
| `Matches(pattern)` | Regex | `RuleFor(x => x.Phone).Matches(@"^\d{10,11}$")` |
| `Must(predicate)` | Validação customizada | `RuleFor(x => x.Code).Must(BeValidCode)` |
| `Equal(value)` | Igual a | `RuleFor(x => x.Password).Equal(x => x.ConfirmPassword)` |
| `When(condition)` | Validação condicional | `When(x => x.Type == "A", () => { ... })` |
| `SetValidator()` | Validator aninhado | `RuleFor(x => x.Address).SetValidator(new AddressValidator())` |
| `RuleForEach()` | Validar coleção | `RuleForEach(x => x.Items).SetValidator(new ItemValidator())` |

### Links Úteis

- [Documentação FluentValidation](https://docs.fluentvalidation.net/)
- [FluentValidation no GitHub](https://github.com/FluentValidation/FluentValidation)
- [Exemplos de Validação](https://docs.fluentvalidation.net/en/latest/examples.html)

---

## ❓ FAQ

### P: Posso validar valores que dependem do banco de dados?

**R:** Não diretamente no validator. Validações que dependem de dados do banco devem ser feitas no Handler após a validação passar.

### P: Como validar campos opcionais?

**R:** Use validações que não falham quando o campo é null/vazio:

```csharp
RuleFor(x => x.OptionalField)
    .EmailAddress()
    .When(x => !string.IsNullOrEmpty(x.OptionalField)); // Só valida se não estiver vazio
```

### P: Como criar mensagens de erro dinâmicas?

**R:** Use `WithMessage()` com parâmetros:

```csharp
RuleFor(x => x.Age)
    .GreaterThan(0)
    .WithMessage("A idade deve ser maior que {ComparisonValue}, mas foi {PropertyValue}.");
```

### P: Posso ter múltiplos validators para a mesma classe?

**R:** Sim! Todos serão executados e os erros serão combinados.

### P: Como validar apenas alguns campos em um Update?

**R:** Crie validators específicos ou use `When()` para condições:

```csharp
When(x => !string.IsNullOrEmpty(x.NewPassword), () =>
{
    RuleFor(x => x.NewPassword)
        .MinimumLength(8)
        .WithMessage("A nova senha deve ter pelo menos 8 caracteres.");
});
```

---

## 🎓 Conclusão

Seguindo este guia, você pode criar validações robustas, testáveis e manuteníveis para seu projeto. Lembre-se:

- ✅ Valide formato e estrutura nos Validators
- ✅ Valide regras de negócio nos Handlers
- ✅ Mantenha mensagens claras e específicas
- ✅ Teste seus validators
- ✅ Reutilize validators quando possível

Para dúvidas ou sugestões, consulte a documentação do FluentValidation ou entre em contato com a equipe.



