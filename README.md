# 📄 Layout File Generator (Coodesh Challenge)

Este projeto consiste na geração de arquivos `.txt` a partir de um arquivo JSON, suportando múltiplos leiautes de forma extensível e desacoplada.

> This is a challenge by [Coodesh](https://coodesh.com/)

---

## 🚀 Tecnologias

- C# (.NET 8)
- NUnit (Testes unitários)
- Newtonsoft.Json
- Console Application

---

## 🧠 Arquitetura

O projeto foi estruturado seguindo separação de responsabilidades:

- **Domain**
  - Entidades (Empresa, Documento, Item, Categoria)
  - Regras de negócio (validações)

- **Repository**
  - Leitura de dados via JSON

- **Service**
  - Geração dos arquivos TXT
  - Implementação dos leiautes

- **Application**
  - Orquestração do fluxo (caso de uso)

- **ConsoleApp**
  - Interface com o usuário

---

## ⚙️ Funcionalidades

- Geração de arquivos TXT a partir de JSON
- Suporte a múltiplos leiautes:
  - ✅ Leiaute 01 (original)
  - ✅ Leiaute 02 (com número do item e categorias)
- Validação de integridade:
  - Soma dos itens deve bater com valor do documento
- Geração de linhas:
  - `09` → total por tipo de registro
  - `99` → total geral de linhas
- Testes unitários cobrindo cenários principais

---

## 🏗️ Padrões utilizados

- Strategy → para suportar múltiplos leiautes
- Factory → seleção do gerador por versão
- Separation of Concerns
- Single Responsibility Principle (SRP)

---

## 📂 Estrutura do Projeto

```

/Domain
/Repository
/Service
/Application
/ConsoleApp1
/AvaliacaoDotnet.Tests

````

---

## ▶️ Como executar

### 1. Clonar o repositório

```bash
git clone https://github.com/LuisCarlosGuima/coodesh-layout-generator.git
````

### 2. Abrir no Visual Studio

Abra a solution `.sln`

---

### 3. Executar o projeto

Defina o projeto `ConsoleApp1` como inicial e execute.

---

### 4. Usar o sistema

Menu disponível:

```
1 - Configurar JSON
2 - Configurar diretório de saída
3 - Gerar arquivo
```

Na opção 3, informe o leiaute:

* `1` → Leiaute padrão
* `2` → Leiaute com categorias

---

## 🧪 Executar testes

Via Visual Studio ou CLI:

```bash
dotnet test
```

---

## ⚠️ Regras de negócio

* A soma dos itens deve ser igual ao valor do documento
* Leiaute 02 exige:
  * Número do item
  * Categorias válidas

---

## 📌 Decisões técnicas

* O sistema foi projetado para permitir adição de novos leiautes sem alteração do código existente
* A lógica de geração foi desacoplada da interface (console)
* Validações foram centralizadas no domínio

---

## 📈 Melhorias possíveis

* Injeção de dependência (DI)
* Logs estruturados
* Interface gráfica (UI)
* Exportação para outros formatos (CSV, XML)
* Testes de integração

---

## 👨‍💻 Autor

Luis Carlos Gomes Guimarães