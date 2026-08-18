# 🚀 Exercícios de Introdução ao C# - Capítulo 04

[![Status](https://img.shields.io/badge/status-concluído-brightgreen)]()
[![C#](https://img.shields.io/badge/C%23-10.0-blue)]()
[![.NET](https://img.shields.io/badge/.NET-6.0%2B-purple)]()

## 📋 Sobre o Projeto

Este projeto contém **19 exercícios** de introdução à linguagem C# e .NET, desenvolvidos durante o **Bootcamp Back-End .NET** da **Woman's Code (WMC) 2026**.

Os exercícios abordam conceitos fundamentais como:

- ✅ Entrada e saída de dados
- ✅ Estruturas condicionais (if/else, switch)
- ✅ Laços de repetição (for, while, do-while)
- ✅ Arrays e vetores
- ✅ Operações matemáticas
- ✅ Manipulação de strings
- ✅ Controle de fluxo

---

## 📂 Estrutura do Projeto

```
📁 Exercicios_Cap_04/
├── 📄 Program.cs # Menu principal
├── 📄 Ex01Soma.cs # Soma de dois números
├── 📄 Ex02AntecessorSucessor.cs # Antecessor e sucessor
├── 📄 Ex03Retangulo.cs # Área do retângulo
├── 📄 Ex04ConversorMoedas.cs # Conversor de moedas
├── 📄 Ex05Calculadora.cs # Calculadora simples
├── 📄 Ex06ContagemCrescente.cs # Contagem crescente
├── 📄 Ex07ContagemRegressiva.cs # Contagem regressiva
├── 📄 Ex08Tabuada.cs # Tabuada
├── 📄 Ex09SomaPares.cs # Soma dos números pares
├── 📄 Ex10Login.cs # Login simples
├── 📄 Ex11SomaAteZero.cs # Soma até digitar zero
├── 📄 Ex12ContadorCaracteres.cs # Contador de caracteres
├── 📄 Ex13VerificadorSenha.cs # Verificador de senha
├── 📄 Ex14MaiorElemento.cs # Maior elemento
├── 📄 Ex15MediaVetor.cs # Média de um vetor
├── 📄 Ex16ContagemPares.cs # Contagem de pares
├── 📄 Ex17OrdemInversa.cs # Ordem inversa
├── 📄 Ex18JogoSenha.cs # Jogo da senha
├── 📄 Ex19CaixaEletronico.cs # Caixa eletrônico
├── 📄 Exercicios_Cap_04.csproj # Arquivo de projeto
└── 📄 README.md # Este arquivo
```

---

## 🛠️ Tecnologias Utilizadas

```bash
| Tecnologia | Versão | Finalidade                    |
|------------|--------|-------------------------------|
| **C#**     | 10.0+  | Linguagem de programação      |
| **.NET**   | 6.0+   | Framework de desenvolvimento  |
| **Console**| -      | Interface de linha de comando |
```

---

## 📝 Lista de Exercícios

```bash
| #  | Exercício              | Descrição                                      |
|----|------------------------|------------------------------------------------|
| 01 | Soma de dois números   | Solicita dois números e exibe a soma           |
| 02 | Antecessor e sucessor  | Mostra o antecessor e sucessor de um número    |
| 03 | Área do retângulo      | Calcula área e perímetro de um retângulo       |
| 04 | Conversor de moedas    | Converte reais para dólares                    |
| 05 | Calculadora simples    | Operações básicas (+, -, ×, ÷)                 |
| 06 | Contagem crescente     | Mostra números de 1 a 100                      |
| 07 | Contagem regressiva    | Mostra números de 50 a 1                       |
| 08 | Tabuada                | Exibe tabuada de 1 a 10                        |
| 09 | Soma dos números pares | Soma todos os pares de 1 a 100                 |
| 10 | Login simples          | Valida usuário e senha                         |
| 11 | Soma até digitar zero  | Acumula números até digitar 0                  |
| 12 | Contador de caracteres | Conta caracteres de um nome                    |
| 13 | Verificador de senha   | Valida mínimo de 8 caracteres                  |
| 14 | Maior elemento         | Encontra o maior número e sua posição          |
| 15 | Média de um vetor      | Calcula média de 8 notas                       |
| 16 | Contagem de pares      | Conta quantos números são pares                |
| 17 | Ordem inversa          | Exibe números na ordem inversa                 |
| 18 | Jogo da senha          | Adivinhe o número entre 1 e 100                |
| 19 | Caixa eletrônico       | Calcula notas para saque                       |
```

## 🚀 Como Executar

### Pré-requisitos

- [.NET SDK 6.0 ou superior](https://dotnet.microsoft.com/download)
- [Git](https://git-scm.com/) (opcional, para clonar)
- VS Code ou Visual Studio (opcional)

### Passo a Passo

### 1️⃣ Clonar o repositório (opcional)

```bash
git clone https://github.com/seu-usuario/Exercicios_Cap_04.git
cd Exercicios_Cap_04

2️⃣ Executar o projeto
No terminal (Windows/Linux/macOS):

bash
dotnet run
No VS Code:

Pressione Ctrl + F5 (executar sem depuração)

Ou abra o terminal integrado e execute dotnet run

No Visual Studio:

Abra o arquivo .csproj

Pressione F5 para executar com depuração

3️⃣ Navegar no menu
Após executar, você verá:

==============================
       EXERCÍCIOS C#
==============================

01 - Soma de dois números
02 - Antecessor e sucessor
...
00 - Sair

Escolha um exercício: 
Digite o número do exercício que deseja executar e pressione ENTER.

```

### Atalhos no Terminal VSCode PowerShell

| Ordem | Comando               | O que faz                                         |
| ----- | --------------------- | ------------------------------------------------- |
| 1     | `mkdir NomeDoProjeto` | Cria a pasta do projeto                           |
| 2     | `cd NomeDoProjeto`    | Entra na pasta                                    |
| 3     | `dotnet new console`  | Cria a estrutura de uma aplicação C# Console      |
| 4     | `code .`              | Abrir essa pasta no VSCode                        |
| 5     | `dotnet run`          | Compila e executa o projeto                       |
| 6     | `dotnet build`        | Apenas compila/verifica se o projeto está correto |

## 🎯 Objetivos de Aprendizado

Este projeto foi desenvolvido para praticar:

- Sintaxe básica do C# - Declaração de variáveis, tipos de dados

- Entrada e saída - Console.ReadLine() e Console.WriteLine()

- Conversão de tipos - Convert.ToInt32(), Convert.ToDouble()

- Estruturas condicionais - if/else, switch

- Laços de repetição - for, while, do-while

- Arrays - Declaração, preenchimento e iteração

- Operadores - Aritméticos, lógicos, relacionais

- Organização de código - Classes, métodos estáticos

- Tratamento de erros básico - Validação de entradas

- Interação com usuário - Menus e feedback visual

## 🧪 Testes Manuais

Para cada exercício, alguns casos de teste sugeridos:

```bash
Exercício	 Entrada	Saída Esperada
01	          10, 15	A soma é 25
02	             5	    Antecessor: 4, Sucessor: 6
03	           5, 3	    Área: 15, Perímetro: 16
08	             7	    Tabuada do 7 (7×1=7 ... 7×10=70)
10	       admin, 12345	Login realizado com sucesso
18	       (adivinhe)	Parabéns! Você acertou!
```

## 🤝 Contribuição

Este é um projeto educacional. Sugestões e melhorias são bem-vindas!

Faça um Fork do projeto

Crie sua branch (git checkout -b feature/melhoria)

Commit suas alterações (git commit -m 'Adiciona melhoria')

Push para a branch (git push origin feature/melhoria)

Abra um Pull Request

---

## 📞 Contato

Curso: Bootcamp Back-End .NET - WomakersCode 2/2026

Instrutora: Thamiris

Aluno: Marcia Moreira

## 📄 Licença

Este projeto está sob a licença MIT - veja o arquivo LICENSE para detalhes.

## 🙏 Agradecimentos

Woman's Code (WMC) - Pela oportunidade e conteúdo

Instrutores - Pelas aulas e suporte

Colegas de turma e de squad- Pelo networking e aprendizado coletivo

## ⚠️ Observações

- Os exercícios foram desenvolvidos para fins educacionais.
- Alguns exercícios podem ter validação de entrada básica.
- O código está comentado para facilitar o meu entendimento e estudo.
