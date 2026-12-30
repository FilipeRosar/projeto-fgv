# FGV Vendas

Sistema web de gerenciamento de vendas, desenvolvido como
solução para um desafio técnico de desenvolvimento full stack.

A aplicação permite cadastrar clientes e produtos, realizar
pedidos de venda e consultar o histórico de pedidos, garantindo
a consistência das informações e o controle de estoque.

## Funcionalidades

- Cadastro e consulta de clientes.
- Validação e unicidade de CNPJ.
- Cadastro e consulta de produtos.
- Criação de pedidos com múltiplos produtos.
- Validação de disponibilidade de estoque.
- Cálculo automático do valor total do pedido.
- Baixa de estoque após a confirmação da venda.
- Consulta de pedidos por cliente e período.
- Visualização dos detalhes de um pedido.
- Tratamento centralizado de exceções.

## Tecnologias

### Backend

- C# e .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- Dapper
- SQL Server 2022
- xUnit
- Moq

### Frontend

- Next.js
- React
- TypeScript
- Tailwind CSS
- Axios

### Infraestrutura

- Docker
- Docker Compose
- Git

## Arquitetura

O backend foi desenvolvido utilizando Clean Architecture,
com Repository Pattern e injeção de dependências.

```mermaid
flowchart TD
    Frontend[Next.js] --> API[ASP.NET Core API]
    API --> Application
    Application --> Domain
    Infrastructure --> Application
    Infrastructure --> Domain
    Infrastructure --> Database[(SQL Server)]
```

| Camada | Responsabilidade |
|---|---|
| Domain | Entidades, validações e exceções de domínio |
| Application | Serviços, regras de negócio, DTOs e interfaces |
| Infrastructure | Repositórios, persistência e migrations |
| API | Controllers, configuração e comunicação HTTP |
| Tests | Testes unitários automatizados |

O Entity Framework Core é utilizado para modelagem do banco
de dados e gerenciamento de migrations.

O Dapper é responsável pelas operações de persistência e
consultas ao SQL Server.

A criação de pedidos utiliza transações para garantir que
o registro da venda e a atualização do estoque sejam
realizados de forma atômica.


## Como executar

A maneira recomendada de executar o sistema é utilizando Docker
Compose, sem necessidade de instalar o .NET SDK, Node.js ou
SQL Server diretamente na máquina.

### Pré-requisitos

- Git
- Docker
- Docker Compose

### 1. Clonar o repositório

```bash
git clone https://github.com/FilipeRosar/projeto-fgv.git
cd projeto-fgv
```

### 2. Configurar as variáveis de ambiente

No PowerShell, execute:

```powershell
Copy-Item backend/.env.example backend/.env
```

Edite o arquivo `backend/.env` e defina uma senha forte
para o SQL Server:

```env
MSSQL_SA_PASSWORD=SUBSTITUA_POR_UMA_SENHA_FORTE
```

### 3. Iniciar a aplicação

Na raiz do repositório, execute:

```bash
docker compose --env-file backend/.env up -d --build
```

As migrations são aplicadas automaticamente durante a
inicialização da API.

### 4. Acessar a aplicação

| Serviço | Endereço |
|---|---|
| Frontend | http://localhost:3000 |
| Backend | http://localhost:8080/api |
| SQL Server | localhost,1433 |

### 5. Verificar os containers

```bash
docker compose --env-file backend/.env ps
```

### 6. Encerrar a aplicação

```bash
docker compose --env-file backend/.env down
```

Os dados são preservados no volume do SQL Server.

## Dados iniciais

O banco de dados é inicializado com registros de exemplo
para facilitar a avaliação da aplicação.

Cliente disponível:

- Nome: João da Silva
- CNPJ: 12.345.678/0001-95

Produtos disponíveis:

| Produto | Preço | Estoque inicial |
|---|---:|---:|
| Monitor LED 24" | R$ 899,90 | 5 |
| Teclado USB | R$ 79,90 | 0 |
| Mouse Sem Fio | R$ 119,50 | 10 |

O produto com estoque zerado permite demonstrar a validação
de disponibilidade durante a criação de pedidos.



## Testes automatizados

Os testes unitários foram desenvolvidos com xUnit e Moq,
utilizando o padrão Arrange, Act, Assert (AAA).

Os cenários incluem:

- Validação e normalização de CNPJ.
- Prevenção de CNPJ duplicado.
- Validação de produtos e preços.
- Validação de estoque.
- Cálculo do valor total de pedidos.
- Validação de quantidades e produtos duplicados.
- Consultas e filtros de pedidos.

Para executar os testes, é necessário possuir o .NET 10 SDK.

Na raiz do repositório:

```bash
dotnet test backend/FgvVendas.slnx
```

Os testes unitários utilizam mocks dos repositórios e não
dependem de uma instância do SQL Server.

## Autor

**Luiz Filipe Rosa de Figueiredo**

- [GitHub](https://github.com/FilipeRosar)
- [LinkedIn](https://www.linkedin.com/in/filipe-rosar/)