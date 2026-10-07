# Sales Goals Manager

Sistema para cadastro e gerenciamento de metas de vendas desenvolvido em **C#/.NET**, com arquitetura em camadas, aplicação desktop WPF, API REST e testes unitários.

O objetivo do projeto é permitir o gerenciamento de metas comerciais associadas a vendedores e produtos, aplicando regras de negócio específicas de acordo com o tipo de meta e categoria do produto.

---

# Funcionalidades

✅ Cadastro, edição e exclusão de vendedores

✅ Cadastro, edição e exclusão de produtos

✅ Cadastro, edição e exclusão de metas de vendas

✅ Consulta e busca de metas cadastradas

✅ Validação de regras de negócio

✅ Persistência de dados em banco de dados SQL Server, com índice único para evitar metas duplicadas

✅ API REST completa (CRUD) para Vendedor, Produto e Meta

✅ Tratamento global de exceções na API, com respostas padronizadas (`ProblemDetails`)

✅ Injeção de Dependência centralizada, compartilhada entre WPF e API

✅ Testes unitários utilizando xUnit

---

# Regras de Negócio

O sistema possui validações para garantir a consistência das informações cadastradas.

Algumas regras implementadas:

- Não permitir cadastro de metas sem vendedor.
- Não permitir cadastro de metas sem produto.
- O valor da meta deve ser maior que zero.
- Validação de campos obrigatórios.
- Compatibilidade entre o tipo da meta e o produto selecionado.
- Aplicação de regras específicas para metas baseadas em litros (só produtos líquidos).
- Não permitir duas metas idênticas para o mesmo vendedor, produto e periodicidade — garantido tanto na validação de negócio quanto por índice único no banco de dados.
- Não permitir cadastro de vendedor sem nome.
- Não permitir cadastro de produto sem nome.
- Não permitir vendedores ou produtos duplicados (mesmo nome, ignorando maiúsculas/minúsculas).
- Validação das informações antes da persistência dos dados.

### Tipos de Meta

| Tipo | Descrição |
|--------|-----------|
| R$ | Valor monetário |
| L | Litros |
| UN | Unidades |

### Categoria de Produto

| Categoria | Descrição |
|--------|-----------|
| Liquido | Barris, garrafas e latas |
| Diversos | Acessórios e demais produtos |

### Periodicidade

As metas podem ser configuradas como **Diária**, **Semanal** ou **Mensal**.

---

# Arquitetura da Solução

A solução foi desenvolvida seguindo o princípio de **separação de responsabilidades**, mantendo a interface desacoplada das regras de negócio. Tanto a aplicação desktop quanto a API consomem a mesma camada de regra de negócio, que concentra o acesso a dados via Entity Framework Core — sem comunicação HTTP entre WPF e API.

```text
SalesGoalsManager
│
├── SalesGoalsManager.RegraDeNegocio
├── SalesGoalsManager.RegraDeNegocio.Testes
├── SalesGoalsManager.WPF
└── SalesGoalsManager.Api
```

```text
   SalesGoalsManager.WPF          SalesGoalsManager.Api
            │                              │
            └──────────────┬───────────────┘
                            ▼
            SalesGoalsManager.RegraDeNegocio
       (Entidades, DTOs, Repositórios, Cadastros,
         Consultas, Validações, Contexto EF Core)
                            │
                            ▼
                      SQL Server
```

## Injeção de Dependência

Cada projeto expõe um método de extensão de `IServiceCollection`, registrado no seu respectivo *Composition Root*:

- `SalesGoalsManager.RegraDeNegocio/DependencyInjection/ServiceCollectionExtensions.cs` — método `AddRegraDeNegocio()`, registra `DbContext`, repositórios, validações, consultas e cadastros. É o único lugar que conhece os detalhes de registro dessa camada; não depende de WPF nem de ASP.NET Core.
- `SalesGoalsManager.WPF/DependencyInjection/ServiceCollectionExtensions.cs` — método `AddViewModels()`, registra os ViewModels da aplicação desktop.

O `App.xaml.cs` (WPF) e o `Program.cs` (API) são os únicos pontos que chamam `AddRegraDeNegocio()` diretamente — cada ViewModel ou Controller recebe suas dependências via injeção no construtor, sem nenhum `Service Locator` espalhado pelo código.

## SalesGoalsManager.RegraDeNegocio

Camada responsável pela lógica de domínio da aplicação. É a única camada que conhece o Entity Framework Core e o banco de dados.

Contém:

- `Dto/` — objetos de transferência de dados **compartilhados entre WPF e API** (um único `MetaVendedorDto`, `ProdutoDto` e `VendedorDto` usados em toda a solução, sem duplicação nem mapeamento entre camadas)
  - `Dto/Enum/` — enums de domínio (`Periodicidade`, `TipoMeta`)
- `Entidades/` — entidades mapeadas pelo Entity Framework Core
  - `Entidades/Contexto/` — `DbContext` e configuração do Entity Framework Core
- `Interfaces/` — contratos dos repositórios (`IMetaRepositorio`, `IProdutoRepositorio`, `IVendedorRepositorio`)
- `Repositorios/` — implementação de acesso a dados via EF Core
- `Cadastro/` — classes de orquestração de salvar/editar/excluir (`MetaCadastro`, `ProdutoCadastro`, `VendedorCadastro`)
- `Consulta/` — classes de leitura/listagem (`MetaConsulta`, `ProdutoConsulta`, `VendedorConsulta`)
- `Validacao/` — regras de validação de negócio para cada entidade
- `Comuns/` — classes utilitárias compartilhadas, incluindo `NotifyPropertyChangedBase` (usada pelos DTOs para suportar binding reativo no WPF sem depender do WPF)
- `Extensoes/` — métodos de extensão (string, enum) e exceções customizadas
- `Migrations/` — histórico de migrations do banco de dados
- `DependencyInjection/` — registro centralizado das dependências da camada

### Principais entidades

- Meta
- Produto
- Vendedor

---

## SalesGoalsManager.Api

Projeto ASP.NET Core responsável por disponibilizar os serviços da aplicação via HTTP, consumindo diretamente as classes de `RegraDeNegocio`.

### Controllers

| Controller | Endpoints |
|---|---|
| `MetaController` | `GET /Meta`, `GET /Meta/{id}`, `POST /Meta`, `PUT /Meta/{id}`, `DELETE /Meta/{id}` |
| `ProdutoController` | `GET /Produto`, `GET /Produto/{id}`, `POST /Produto`, `PUT /Produto/{id}`, `DELETE /Produto/{id}` |
| `VendedorController` | `GET /Vendedor`, `GET /Vendedor/{id}`, `POST /Vendedor`, `PUT /Vendedor/{id}`, `DELETE /Vendedor/{id}` |

### Tratamento de erros

Um middleware global (`Middlewares/ExceptionHandlingMiddleware.cs`) centraliza o tratamento de exceções de toda a API:

- Erros de validação de negócio (`ValidacaoDadosException`) retornam `400 Bad Request`, com a mensagem de validação no corpo da resposta.
- Qualquer outra exceção não tratada retorna `500 Internal Server Error`, com uma mensagem genérica — o detalhe do erro é registrado em log no servidor, nunca exposto ao cliente.

Isso elimina a repetição de `try/catch` em cada Controller e padroniza o formato de erro retornado (`ProblemDetails`).

A API permite que outras aplicações (por exemplo, um front-end web) possam consumir as funcionalidades do sistema além da aplicação desktop.

---

## SalesGoalsManager.WPF

Aplicação Desktop desenvolvida utilizando WPF e padrão MVVM. Consome a camada `RegraDeNegocio` diretamente (sem HTTP), com todas as dependências injetadas via construtor.

### Telas

- **Tela Inicial** — listagem, busca e exclusão de metas cadastradas
- **Cadastro de Meta** — cadastro e edição de metas, com seleção de vendedor, produto, tipo de meta e periodicidade
- **Cadastro de Vendedor** — cadastro e edição de vendedores
- **Cadastro de Produto** — cadastro e edição de produtos, com seleção de categoria

### Estrutura

- `Interface/` — Views (`.xaml`) e ViewModels
- `Interface/Converters/` — conversores de binding (formatação monetária, comparação de enum, etc.)
- `Comuns/` — classes base de ViewModel e `RelayCommand`
- `DependencyInjection/` — registro dos ViewModels da aplicação

O objetivo é manter a interface desacoplada das regras de negócio, facilitando manutenção e evolução do sistema. ViewModels que precisam abrir outras telas (como editar uma meta) recebem *factories* (`Func<T, TViewModel>`) via construtor, em vez de resolver dependências diretamente do container.

---

## SalesGoalsManager.RegraDeNegocio.Testes

Projeto responsável pelos testes unitários utilizando xUnit.

O foco dos testes é garantir a integridade das validações e regras de negócio da aplicação, com classes de teste organizadas por camada:

- `Validacao/` — `MetaVendedorValidacaoTestes`
- `Cadastro/` — `CadastroProdutoTeste`, `CadastroVendedorTeste`
- `Consulta/` — reservado para testes das classes de consulta

---

# Padrões e Conceitos Utilizados

- MVVM (Model-View-ViewModel)
- Repository Pattern
- DTO Pattern
- Entity Framework Core (Code First)
- Injeção de Dependência via construtor (Constructor Injection), com Composition Root único por aplicação
- Factory Pattern (`Func<T, TViewModel>`) para criação de ViewModels parametrizados
- Middleware de tratamento global de exceções
- REST API
- Orientação a Objetos
- Separação de Responsabilidades
- Validações de Domínio

---

# Persistência de Dados

O projeto utiliza:

- SQL Server (LocalDB por padrão em ambiente de desenvolvimento)
- Entity Framework Core
- Migrations (Code First)

As tabelas e estruturas do banco de dados são gerenciadas através das migrations do Entity Framework, localizadas no projeto `SalesGoalsManager.RegraDeNegocio`. A tabela `Meta` possui um índice único composto (`VendedorId` + `ProdutoId` + `Periodicidade`), garantindo no próprio banco a regra de não duplicidade de metas.

---

# API

A aplicação disponibiliza endpoints REST para manipulação completa (CRUD) das três entidades principais do sistema.

### Vendedores

```http
GET    /Vendedor
GET    /Vendedor/{id}
POST   /Vendedor
PUT    /Vendedor/{id}
DELETE /Vendedor/{id}
```

### Produtos

```http
GET    /Produto
GET    /Produto/{id}
POST   /Produto
PUT    /Produto/{id}
DELETE /Produto/{id}
```

### Metas

```http
GET    /Meta
GET    /Meta/{id}
POST   /Meta
PUT    /Meta/{id}
DELETE /Meta/{id}
```

A documentação completa dos endpoints pode ser acessada através do Swagger ao executar a API (`/swagger`).

---

# Tecnologias Utilizadas

## Backend

- C#
- .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server

## Desktop

- WPF
- XAML
- MVVM
- Microsoft.Extensions.DependencyInjection

## Testes

- xUnit

## Ferramentas

- Visual Studio
- Git
- GitHub

---

# Como Executar o Projeto

## Pré-requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB (instalado junto com o Visual Studio) ou outra instância SQL Server acessível
- Visual Studio 2022 (recomendado) ou `dotnet` CLI

## 1. Clonar o Repositório

```bash
git clone https://github.com/Dougmgm/SalesGoalsManager.git
```

## 2. Configurar a Connection String

Verifique o arquivo `appsettings.json` em `SalesGoalsManager.Api` e ajuste a connection string, se necessário, para apontar para sua instância SQL Server:

```json
"ConnectionStrings": {
  "SalesGoalsManagerConnectionString": "Server=(localdb)\\mssqllocaldb;Database=SalesGoalsManagerDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

A aplicação WPF usa a mesma connection string, definida como constante em `App.xaml.cs`.

## 3. Restaurar Pacotes

```bash
dotnet restore
```

## 4. Aplicar as Migrations

```bash
cd SalesGoalsManager.RegraDeNegocio
dotnet ef database update
```

## 5. Executar a API

```bash
dotnet run --project SalesGoalsManager.Api
```

A API estará disponível em `https://localhost:7109` (verifique a porta exata em `launchSettings.json`), com Swagger em `/swagger`.

## 6. Executar a Aplicação Desktop

Abra a solução no Visual Studio e defina:

```text
SalesGoalsManager.WPF
```

como projeto de inicialização, e execute (F5).

---

# Estrutura do Projeto

```text
SalesGoalsManager.RegraDeNegocio
├── Cadastro
│   ├── MetaCadastro.cs
│   ├── ProdutoCadastro.cs
│   └── VendedorCadastro.cs
├── Comuns
│   ├── Constantes.cs
│   └── NotifyPropertyChangedBase.cs
├── Consulta
│   ├── MetaConsulta.cs
│   ├── ProdutoConsulta.cs
│   └── VendedorConsulta.cs
├── DependencyInjection
│   └── ServiceCollectionExtensions.cs
├── Dto
│   ├── MetaVendedorDto.cs
│   ├── ProdutoDto.cs
│   ├── VendedorDto.cs
│   └── Enum
│       ├── Periodicidade.cs
│       └── TipoMeta.cs
├── Entidades
│   ├── Meta.cs
│   ├── Produto.cs
│   ├── Vendedor.cs
│   └── Contexto
│       └── SalesGoalsManagerDbContext.cs
├── Extensoes
│   ├── ExtensaoEnum.cs
│   ├── ExtensaoString.cs
│   ├── Validacoes.cs
│   └── Exceptions
│       └── ValidacaoDadosException.cs
├── Interfaces
│   ├── IMetaRepositorio.cs
│   ├── IProdutoRepositorio.cs
│   └── IVendedorRepositorio.cs
├── Migrations
├── Repositorios
│   ├── MetaRepositorio.cs
│   ├── ProdutoRepositorio.cs
│   └── VendedorRepositorio.cs
└── Validacao
    ├── MetaVendedorValidacao.cs
    ├── CadastroProdutoValidacao.cs
    └── CadastroVendedorValidacao.cs
```

```text
SalesGoalsManager.Api
├── Controllers
│   ├── MetaController.cs
│   ├── ProdutoController.cs
│   └── VendedorController.cs
├── Middlewares
│   └── ExceptionHandlingMiddleware.cs
└── Program.cs
```

```text
SalesGoalsManager.WPF
├── App.xaml.cs
├── Comuns
│   ├── Comandos.cs
│   ├── RelayCommand.cs
│   └── ViewModelBase.cs
├── DependencyInjection
│   └── ServiceCollectionExtensions.cs
└── Interface
    ├── CadastroMeta.xaml(.cs)
    ├── CadastroProduto.xaml(.cs)
    ├── CadastroVendedor.xaml(.cs)
    ├── TelaInicial.xaml(.cs)
    ├── Converters
    └── ViewModel
```

---

# Melhorias Futuras

- [ ] Autenticação e autorização (JWT)
- [ ] Paginação nos endpoints de listagem
- [ ] Testes de integração da API
- [ ] Testes unitários para as classes de Consulta (com mock de repositório)
- [ ] Pipeline de CI (build + testes a cada push)
- [ ] Exportação de metas para Excel
- [ ] Front-end web (Angular) consumindo a API
- [ ] Deploy da API em nuvem

---

# Testes

Os testes unitários podem ser executados através do comando:

```bash
dotnet test
```

Atualmente os testes cobrem as regras de validação (Meta, Produto, Vendedor) e as classes de orquestração de cadastro (`Cadastro/`).

---



# Autor

## Douglas Menchon

Desenvolvedor .NET com experiência em desenvolvimento e manutenção de sistemas corporativos.

### Tecnologias

- C#
- .NET
- WPF
- XAML
- ASP.NET Core
- Entity Framework Core
- SQL Server
- Oracle / PL-SQL
- APIs REST
- NUnit
- xUnit
- Git

### Contato

- LinkedIn: https://www.linkedin.com/in/douglas-menchon/
- GitHub: https://github.com/Dougmgm

---

⭐ Projeto desenvolvido para estudo, aplicação de conceitos de arquitetura de software, orientação a objetos e desenvolvimento de aplicações corporativas utilizando a plataforma .NET.