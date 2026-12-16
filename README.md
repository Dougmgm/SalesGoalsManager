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
- Categoria do produto obrigatória.
- Não permitir excluir vendedor ou produto que possua metas vinculadas (mensagem amigável, sem exclusão em cascata).
- Não permitir alterar a categoria de um produto para não líquido se ele possuir metas em litros.
- Validação das informações antes da persistência dos dados.

> A chave de unicidade da meta é **Vendedor + Produto + Periodicidade**. O tipo da meta não faz parte da chave: um vendedor pode ter várias metas do mesmo tipo (ex.: R$) para produtos ou periodicidades diferentes, mas não duas metas para o mesmo produto e periodicidade.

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

A solução segue a **Onion Architecture**: as dependências sempre apontam para o centro. O núcleo (Domain + Application) concentra as regras de negócio e não conhece banco de dados, WPF ou ASP.NET Core. WPF e API são camadas externas que consomem **a mesma Application**: uma regra alterada vale ao mesmo tempo no Desktop e na Web, sem comunicação HTTP entre WPF e API.

```text
SalesGoalsManager
│
├── SalesGoalsManager.Domain           (núcleo)
├── SalesGoalsManager.Application      (regras de negócio / casos de uso)
├── SalesGoalsManager.Infrastructure   (EF Core, SQL Server, migrations)
├── SalesGoalsManager.Api              (apresentação Web)
├── SalesGoalsManager.WPF              (apresentação Desktop)
└── SalesGoalsManager.Testes
```

```text
        SalesGoalsManager.Api        SalesGoalsManager.WPF        ← camadas externas (UI)
                 │      └──────┬──────┘      │
                 │             ▼             │
                 │   SalesGoalsManager.Infrastructure             ← implementa os repositórios (EF Core)
                 │             │
                 └──────┬──────┘
                        ▼
            SalesGoalsManager.Application                         ← validações, cadastros, consultas,
                        │                                            DTOs e interfaces de repositório
                        ▼
              SalesGoalsManager.Domain                            ← entidades, enums, exceção de negócio
```

| Projeto | Depende de | Não pode depender de |
|---|---|---|
| Domain | — | qualquer outro |
| Application | Domain | Infrastructure, EF Core, WPF, ASP.NET |
| Infrastructure | Application | WPF, ASP.NET |
| Api / WPF | Application, Infrastructure | um ao outro |

A Application define as interfaces dos repositórios (`IMetaRepositorio`, ...) e a Infrastructure as implementa (inversão de dependência). Por isso as regras podem ser testadas com repositórios em memória, sem banco.

## Injeção de Dependência

Cada camada expõe um método de extensão de `IServiceCollection`, chamado pelo *Composition Root* de cada aplicação:

- `SalesGoalsManager.Application/DependencyInjection` — `AddApplication()`: validações, cadastros e consultas.
- `SalesGoalsManager.Infrastructure/DependencyInjection` — `AddInfrastructure(connectionString)`: `IDbContextFactory` e repositórios.
- `SalesGoalsManager.WPF/DependencyInjection` — `AddViewModels()`: ViewModels e *factories* de telas.

O `Program.cs` (API) e o `App.xaml.cs` (WPF) são os únicos pontos que chamam `AddApplication()` e `AddInfrastructure()`. Cada ViewModel ou Controller recebe suas dependências via construtor.

Os repositórios usam `IDbContextFactory`: cada operação abre e descarta o próprio `DbContext`. Isso é necessário no WPF, que não tem escopo por requisição; um `DbContext` único viveria a aplicação inteira e, após um erro de gravação, manteria a entidade inválida rastreada, fazendo todas as gravações seguintes falharem.

## SalesGoalsManager.Domain

Núcleo da solução, sem dependências externas.

- `Entidades/` — `Meta`, `Produto`, `Vendedor`
- `Enums/` — `Periodicidade`, `TipoMeta`, `CategoriaProduto`
- `Exceptions/` — `ValidacaoDadosException`, a única exceção de regra de negócio (a API a converte em `400 Bad Request`)

## SalesGoalsManager.Application

Regras de negócio compartilhadas entre WPF e API.

- `Dto/` — `MetaVendedorDto`, `ProdutoDto` e `VendedorDto`, **os mesmos para WPF e API**
- `Interfaces/` — contratos dos repositórios
- `Validacao/` — regras de validação de cada entidade
- `Cadastro/` — salvar/editar/excluir (`MetaCadastro`, `ProdutoCadastro`, `VendedorCadastro`), incluindo o bloqueio de exclusão com metas vinculadas
- `Consulta/` — leitura, listagem e busca (`MetaConsulta`, `ProdutoConsulta`, `VendedorConsulta`)
- `Comuns/` — `Constantes` (mensagens) e `NotifyPropertyChangedBase` (binding reativo no WPF sem depender do WPF)
- `Extensoes/` — métodos de extensão
- `DependencyInjection/` — `AddApplication()`

## SalesGoalsManager.Infrastructure

Única camada que conhece o Entity Framework Core e o SQL Server.

- `Contexto/` — `SalesGoalsManagerDbContext` e mapeamentos
- `Repositorios/` — implementação das interfaces da Application (converte violação do índice único e de FK em `ValidacaoDadosException`)
- `Migrations/` — histórico de migrations
- `DbContextDesignTimeFactory.cs` — usado pelo `dotnet ef`
- `DependencyInjection/` — `AddInfrastructure()`

---

## SalesGoalsManager.Api

Projeto ASP.NET Core (camada de apresentação Web). Os Controllers dependem **apenas da Application** (`*Consulta` e `*Cadastro`), nunca de repositórios ou do EF Core.

### Controllers

| Controller | Endpoints |
|---|---|
| `MetaController` | `GET /Meta?busca=`, `GET /Meta/{id}`, `POST /Meta`, `PUT /Meta/{id}`, `DELETE /Meta/{id}` |
| `ProdutoController` | `GET /Produto`, `GET /Produto/{id}`, `POST /Produto`, `PUT /Produto/{id}`, `DELETE /Produto/{id}` |
| `VendedorController` | `GET /Vendedor`, `GET /Vendedor/{id}`, `POST /Vendedor`, `PUT /Vendedor/{id}`, `DELETE /Vendedor/{id}` |

- `{id}` aceita apenas números; um id inválido ou inexistente retorna `404 Not Found`.
- Em `POST /Meta`, `vendedor` e `produto` são os **Ids**; `nomeVendedor` e `produtoNome` são apenas informativos.
- `POST` sempre cria um novo registro (um `id` no corpo é ignorado).

### Tratamento de erros

Um middleware global (`Middlewares/ExceptionHandlingMiddleware.cs`) centraliza o tratamento de exceções de toda a API:

- Erros de regra de negócio (`ValidacaoDadosException`) retornam `400 Bad Request`, com a mensagem de validação no corpo da resposta.
- Qualquer outra exceção não tratada retorna `500 Internal Server Error`, com uma mensagem genérica. O detalhe do erro é registrado em log no servidor, nunca exposto ao cliente.

Não há `try/catch` nos Controllers. O formato de erro é padronizado (`ProblemDetails`, `application/problem+json`).

---

## SalesGoalsManager.WPF

Aplicação Desktop desenvolvida utilizando WPF e padrão MVVM. Consome a Application diretamente (sem HTTP), com todas as dependências injetadas via construtor.

### Telas

- **Tela Inicial** — listagem, busca, edição e exclusão de metas; acesso às telas de Vendedores e Produtos
- **Cadastro de Meta** — cadastro e edição de metas, com seleção de vendedor, produto, tipo de meta e periodicidade
- **Vendedores** — listagem, cadastro, edição e exclusão de vendedores
- **Produtos** — listagem, cadastro, edição e exclusão de produtos, com seleção de categoria

### Estrutura

- `Interface/` — Views (`.xaml`) e ViewModels
- `Interface/Converters/` — conversores de binding (formatação monetária, comparação de enum, etc.)
- `Comuns/` — classes base de ViewModel e `RelayCommand`
- `DependencyInjection/` — registro dos ViewModels da aplicação

ViewModels que precisam abrir outras telas recebem *factories* (`Func<TDto?, TViewModel>`: `null` = cadastro, DTO = edição) via construtor, em vez de resolver dependências diretamente do container.

---

## SalesGoalsManager.Testes

Testes unitários com xUnit. Não dependem de banco de dados: as regras da Application são testadas com repositórios em memória (`Fakes/`).

- `Validacao/` — `MetaVendedorValidacaoTestes`, `CadastroProdutoValidacaoTestes`, `CadastroVendedorValidacaoTestes`
- `Cadastro/` — `MetaCadastroTestes`, `ProdutoCadastroTestes`, `VendedorCadastroTestes` (orquestração, bloqueio de exclusão, troca de categoria)
- `Consulta/` — `MetaConsultaTestes` (busca)
- `Api/` — `ExceptionHandlingMiddlewareTestes` (mapeamento de exceções para 400/500)
- `Fakes/` — repositórios em memória
---

# Padrões e Conceitos Utilizados

- MVVM (Model-View-ViewModel)
- Onion Architecture (Domain, Application, Infrastructure e camadas de apresentação)
- Inversão de Dependência (interfaces na Application, implementação na Infrastructure)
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

As tabelas e estruturas do banco de dados são gerenciadas através das migrations do Entity Framework, localizadas no projeto `SalesGoalsManager.Infrastructure`. A tabela `Meta` possui um índice único composto (`VendedorId` + `ProdutoId` + `Periodicidade`), garantindo no próprio banco a regra de não duplicidade de metas.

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
GET    /Meta?busca={termo}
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

A aplicação WPF usa a mesma connection string, definida como constante em `App.xaml.cs`, e o `dotnet ef` usa a definida em `SalesGoalsManager.Infrastructure/DbContextDesignTimeFactory.cs`. Ao trocar de servidor, ajuste os três pontos.

## 3. Restaurar Pacotes

```bash
dotnet restore
```

## 4. Aplicar as Migrations

```bash
cd SalesGoalsManager.Infrastructure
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
SalesGoalsManager.Domain
├── Entidades
│   ├── Meta.cs
│   ├── Produto.cs
│   └── Vendedor.cs
├── Enums
│   ├── CategoriaProduto.cs
│   ├── Periodicidade.cs
│   └── TipoMeta.cs
└── Exceptions
    └── ValidacaoDadosException.cs
```

```text
SalesGoalsManager.Application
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
│   └── ServiceCollectionExtensions.cs   (AddApplication)
├── Dto
│   ├── MetaVendedorDto.cs
│   ├── ProdutoDto.cs
│   └── VendedorDto.cs
├── Extensoes
│   ├── ExtensaoEnum.cs
│   └── Validacoes.cs
├── Interfaces
│   ├── IMetaRepositorio.cs
│   ├── IProdutoRepositorio.cs
│   └── IVendedorRepositorio.cs
└── Validacao
    ├── MetaVendedorValidacao.cs
    ├── CadastroProdutoValidacao.cs
    └── CadastroVendedorValidacao.cs
```

```text
SalesGoalsManager.Infrastructure
├── Contexto
│   └── SalesGoalsManagerDbContext.cs
├── DependencyInjection
│   └── ServiceCollectionExtensions.cs   (AddInfrastructure)
├── Migrations
├── Repositorios
│   ├── MetaRepositorio.cs
│   ├── ProdutoRepositorio.cs
│   └── VendedorRepositorio.cs
└── DbContextDesignTimeFactory.cs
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
│   ├── RelayCommand.cs
│   └── ViewModelBase.cs
├── DependencyInjection
│   └── ServiceCollectionExtensions.cs   (AddViewModels)
└── Interface
    ├── CadastroMeta.xaml(.cs)
    ├── CadastroProduto.xaml(.cs)
    ├── CadastroVendedor.xaml(.cs)
    ├── ConsultaProduto.xaml(.cs)
    ├── ConsultaVendedor.xaml(.cs)
    ├── TelaInicial.xaml(.cs)
    ├── Converters
    └── ViewModel
```

```text
SalesGoalsManager.Testes
├── Api
├── Cadastro
├── Consulta
├── Fakes
└── Validacao
```

---

# Melhorias Futuras

- [ ] Autenticação e autorização (JWT)
- [ ] Paginação nos endpoints de listagem
- [ ] Testes de integração da API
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

Os testes não dependem de banco de dados e cobrem as validações (Meta, Produto, Vendedor), os cadastros (`Cadastro/`, incluindo bloqueio de exclusão e troca de categoria), a busca de metas (`Consulta/`) e o tratamento de erros da API (`Api/`).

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