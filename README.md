# 🧮 Calculadora em C#

> Calculadora simples de console feita em C# com .NET 11, criada para praticar métodos, namespace, `public static` e organização de código em arquivos separados.

![Status](https://img.shields.io/badge/status-em%20desenvolvimento-yellow)
![C#](https://img.shields.io/badge/C%23-console-purple)
![.NET](https://img.shields.io/badge/.NET-11-blue)

## 📌 Status

🟡 **Em desenvolvimento** — as operações básicas já estão implementadas e o programa executa um exemplo fixo no terminal.

A lógica fica separada em métodos estáticos na classe `Metodos`, dentro do namespace `Calculadora`. O `Program.cs` importa esses métodos com `using static`, executa um exemplo e mostra o resultado no terminal.

## 🧮 Métodos disponíveis

| Método | Operação |
| --- | --- |
| `Adicao(n1, n2)` | Soma dois números inteiros |
| `Subtrair(n1, n2)` | Subtrai o segundo número do primeiro |
| `Multiplicar(n1, n2)` | Multiplica dois números inteiros |
| `Dividir(n1, n2)` | Faz a divisão inteira |
| `Proporcao(n1, n2)` | Retorna o resto da divisão inteira |

`Dividir` lança `DivideByZeroException` quando o segundo número é zero.

## ▶️ Como executar

Pré-requisito: SDK do .NET 11 instalado.

```bash
dotnet run
```

## 💡 Exemplo atual

O `Program.cs` usa valores fixos e chama `Adicao(1, 2)`:

```text
 Resultado >>> 1+2=3
```

## 🛠️ Uso dos métodos

```csharp
using static Calculadora.Metodos;

var soma = Adicao(10, 5);
var subtracao = Subtrair(10, 5);
var multiplicacao = Multiplicar(10, 5);
var divisao = Dividir(10, 5);
var resto = Proporcao(10, 5);
```

## 📁 Estrutura

```text
calculadoraEmCSharp/
├── .gitignore
├── Program.cs
├── README.md
├── calculadoraEmCSharp.csproj
├── matematica/
│   └── metodos.cs
└── version/
    └── readme_v1.md
```

- `Program.cs`: executa o exemplo atual e exibe o resultado.
- `matematica/metodos.cs`: contém a classe `Metodos` com as operações matemáticas.
- `calculadoraEmCSharp.csproj`: configuração do projeto .NET 11.
- `.gitignore`: impede que arquivos gerados, como `bin/` e `obj/`, sejam versionados.
- `version/readme_v1.md`: versão anterior deste README.
