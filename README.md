# Gerenciador e Limpador de Templates de Prompts

[![CI](https://github.com/OWNER/REPO/actions/workflows/ci.yml/badge.svg)](https://github.com/OWNER/REPO/actions/workflows/ci.yml)

Programa em **C# / .NET** que recebe um texto base com variáveis (ex.: `Olá {nome}, resuma o texto: {texto}`), substitui pelos valores informados e higieniza a string resultante.

> Trabalho da disciplina de Engenharia de Software II — demonstração de testes de unidade e CI/CD com GitHub Actions em múltiplos sistemas operacionais e versões da linguagem.

## Funcionalidades

- **Substituição de variáveis** no formato `{nome}` por valores informados.
- **Variável ausente**: por padrão mantém o placeholder; opcionalmente lança erro (`ThrowOnMissingVariable`).
- **Higienização**: remove espaços duplicados, colapsa quebras de linha excessivas, normaliza terminadores de linha (Windows/Unix) e remove espaços nas extremidades.
- **Entradas nulas/vazias** tratadas sem quebrar a execução.
- **Limite de tamanho**: valida se o texto final ultrapassa um máximo de caracteres (`MaxLength`).

## Estrutura

```
src/
  PromptTemplate/        Biblioteca com a lógica (PromptTemplateManager)
  PromptTemplate.Cli/    Pequeno programa de linha de comando que usa a biblioteca
tests/
  PromptTemplate.Tests/  Testes de unidade (xUnit)
.github/workflows/ci.yml CI/CD no GitHub Actions
```

## Pré-requisitos

- [.NET SDK 8](https://dotnet.microsoft.com/download) ou [.NET SDK 9](https://dotnet.microsoft.com/download).
  Os projetos têm multi-targeting para `net8.0` e `net9.0`.

## Como executar

```bash
# Restaurar e compilar
dotnet build

# Rodar o programa de exemplo (usa valores padrão)
dotnet run --project src/PromptTemplate.Cli

# Rodar passando variáveis
dotnet run --project src/PromptTemplate.Cli -- nome=Maria texto="  Resuma   isto  "
```

## Como rodar os testes

```bash
# Todos os frameworks
dotnet test

# Apenas uma versão específica
dotnet test --framework net8.0
dotnet test --framework net9.0
```

## Exemplo de uso da biblioteca

```csharp
using PromptTemplate;

var manager = new PromptTemplateManager();

string resultado = manager.Render(
    "Olá {nome},  resuma o texto:\n\n\n{texto}",
    new Dictionary<string, string?>
    {
        ["nome"] = "Maria",
        ["texto"] = "Engenharia   de   Software",
    },
    new RenderOptions { MaxLength = 2000 });

// "Olá Maria, resuma o texto:\n\nEngenharia de Software"
```

## CI/CD — GitHub Actions

O workflow [`.github/workflows/ci.yml`](.github/workflows/ci.yml) executa o build e os testes automaticamente a cada `push` e `pull request`. A matriz cobre:

- **Sistemas operacionais**: Ubuntu, macOS e Windows.
- **Versões da linguagem**: .NET 8 e .NET 9.

Resultando em **6 combinações** (3 SOs × 2 versões) executadas em paralelo.
