# 🛡️ UniValidator

Uma biblioteca .NET simples para validação de identificadores brasileiros e e-mails — feita como projeto de faculdade.

> Este projeto utiliza .NET 10.

## 🚀 O que faz

O UniValidator oferece validadores pequenos e focados para:

- CPF (Cadastro de Pessoas Físicas)
- CNPJ (Cadastro Nacional da Pessoa Jurídica)
- CEP (Código de Endereçamento Postal)
- Endereços de e-mail

Cada validador é leve, fácil de usar e adequado para aprendizado e projetos pequenos.

## 📁 Estrutura do projeto

Pasta raiz (solução: UniValidator.slnx)

- /src
  - /UniValidator
	- Classes de validação (CPF, CNPJ, CEP, Email)
	- Extensões e helpers
- /tests
  - /UniValidator.Tests
	- Testes unitários para cada validador
- .gitignore
- UniValidator.slnx
- README.md

## 🧪 Instalação

- Clone o repositório
- Abra a solução no Visual Studio ou VS Code
- Compile a solução (utiliza .NET 10)

Ou adicione como referência de projeto em outras soluções.

## 💡 Exemplo de uso

Exemplo em C# de uso típico:

```csharp
using UniValidator;

var cpf = "123.456.789-09";
var isCpfValid = CpfValidator.IsValid(cpf);

var cnpj = "12.345.678/0001-95";
var isCnpjValid = CnpjValidator.IsValid(cnpj);

var cep = "01001-000";
var isCepValid = CepValidator.IsValid(cep);

var email = "user@example.com";
var isEmailValid = EmailValidator.IsValid(email);

Console.WriteLine($"CPF válido: {isCpfValid}");
Console.WriteLine($"CNPJ válido: {isCnpjValid}");
Console.WriteLine($"CEP válido: {isCepValid}");
Console.WriteLine($"Email válido: {isEmailValid}");
```

Substitua as classes e métodos pelos nomes reais da sua biblioteca, se forem diferentes.

## ✅ Regras de validação (visão geral)

- CPF/CNPJ: normalização de formato + algoritmo oficial de dígitos verificadores
- CEP: normaliza para 8 dígitos, opcionalmente aceita com hífen (NNNNN-NNN)
- Email: padrão básico similar ao RFC (ou usa MailAddress para validação mais rigorosa)

## 🧩 Testes

Adicione testes unitários em /tests/UniValidator.Tests com exemplos representativos de valores válidos e inválidos para cada validador. Use xUnit, NUnit ou MSTest.

Linha de comando (dotnet):

- dotnet test

## 🛠️ Dicas de desenvolvimento

- Mantenha os validadores puros e sem efeitos colaterais para facilitar os testes.
- Normalize a entrada (remova pontuação e espaços) antes de validar.
- Para validação de e-mail, prefira o parsing com System.Net.Mail.MailAddress quando precisar de verificações mais conservadoras.

## 📚 Referências

- Documentação do algoritmo de dígitos verificadores de CPF/CNPJ
- Documentação do .NET 10

## ✍️ Autor

Projeto de faculdade — desenvolvedor: Gabriel Ribeiro 