# Calculadora em C#

Calculadora simples de console feita em C# com .NET 11.

O projeto separa a lógica matemática da execução principal: o método `Somar` recebe dois números inteiros e o tipo da operação, calcula o resultado e devolve o valor para o `Program.cs` exibir no terminal.

## Operações suportadas

| Operador | Operação |
| --- | --- |
| `+` | Adição |
| `-` | Subtração |
| `*` | Multiplicação |
| `/` | Divisão inteira |
| `%` | Resto da divisão |

Se o operador informado não for um dos acima, o método lança `ArgumentException`.

## Como executar

Pré-requisito: SDK do .NET 11 instalado.

```bash
dotnet run
```

## Exemplo atual

O `Program.cs` usa valores fixos para demonstrar o cálculo:

```text
1 + 2 = 3
```

Saída no terminal:

```text
 Resultado >>> 1+2=3
```

## Estrutura

```text
calculadoraEmCSharp/
├── Program.cs
├── calculadoraEmCSharp.csproj
└── matematica/
    └── metodos.cs
```

- `Program.cs`: define os valores do exemplo, chama o método de cálculo e mostra o resultado.
- `matematica/metodos.cs`: contém a classe `Metodo`, no namespace `Calculadora`, com a lógica das operações.
- `calculadoraEmCSharp.csproj`: configuração do projeto .NET.

## Uso do método

```csharp
using static Calculadora.Metodo;

var resultado = Somar(10, "+", 5);
```

Troque `"+"` por `-`, `*`, `/` ou `%` para usar outra operação.
