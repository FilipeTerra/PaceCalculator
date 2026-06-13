# Calculadora de Pace e Previsão de Prova

Utilitário de linha de comando (C# / .NET) para corredores. A partir de uma
**distância** e de um **tempo**, calcula o **pace** (min/km); a partir de um
**pace** e de uma **distância**, projeta o **tempo final** de conclusão de uma prova.

Trabalho da disciplina de Engenharia de Software II — TP5 (CI/CD com GitHub Actions).

## Funcionalidades

- Calcular o pace (min/km) a partir de distância e tempo.
- Projetar o tempo de conclusão a partir de pace e distância.
- Converter pace (min/km) em velocidade (km/h).
- Formatar durações no padrão `hh:mm:ss`.

## Estrutura

| Projeto | Descrição |
| --- | --- |
| `src/PaceCalculator` | Biblioteca com a lógica de cálculo. |
| `src/PaceCalculator.Cli` | Interface de linha de comando. |
| `tests/PaceCalculator.Tests` | Testes de unidade (xUnit). |

## Pré-requisitos

- [.NET SDK](https://dotnet.microsoft.com/download) 8.0 ou 9.0.

## Como executar

```bash
# Calcular o pace de 10 km percorridos em 50 minutos
dotnet run --project src/PaceCalculator.Cli -- pace 10 50:00
# Pace: 5:00 min/km
# Velocidade: 12.00 km/h

# Projetar o tempo de uma prova de 18 km com pace de 5:30 min/km
dotnet run --project src/PaceCalculator.Cli -- predict 18 5:30
# Tempo previsto: 01:39:00

# Converter pace em velocidade
dotnet run --project src/PaceCalculator.Cli -- speed 5:00
# Velocidade: 12.00 km/h
```

Formatos de tempo/pace aceitos: `hh:mm:ss`, `mm:ss` ou minutos decimais (`5.5`).

## Como rodar os testes

```bash
dotnet test
```

São pelo menos 5 testes de unidade, cobrindo:

1. Cálculo exato do pace (10 km em 50 min → 5:00 min/km).
2. Projeção do tempo de conclusão (18 km a 5:30 → 01:39:00).
3. Exceção quando a distância é zero ou negativa.
4. Conversão de pace (min/km) para velocidade (km/h).
5. Formatação de tempo no padrão `hh:mm:ss`.

## Integração contínua (GitHub Actions)

O workflow [`.github/workflows/ci.yml`](.github/workflows/ci.yml) é executado a cada
`push` e `pull_request`, construindo e testando o programa em uma matriz de:

- **3 sistemas operacionais:** Ubuntu, macOS e Windows.
- **2 versões da linguagem:** .NET 8 e .NET 9.

Totalizando 6 combinações por execução.
