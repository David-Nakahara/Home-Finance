# HomeFinance

Sistema de controle de gastos residenciais desenvolvido como desafio técnico. O projeto permite cadastrar pessoas, registrar transações (receitas e despesas) e consultar o saldo de cada pessoa e o total geral.

## Tecnologias utilizadas

### Back-end
- C#
- .NET (ASP.NET Core Web API)
- Entity Framework Core
- SQLite

### Front-end
- React
- TypeScript
- Vite

## Organização do projeto

Separei o back-end em camadas para deixar cada responsabilidade em seu lugar.

```
src/
├── HomeFinance.domain
├── HomeFinance.Application
├── HomeFinance.Infrastructure
└── HomeFinance.Api
```

Cada camada possui uma responsabilidade:

- **Domain:** entidades e enums do sistema.
- **Application:** regras de negócio, DTOs e interfaces.
- **Infrastructure:** Entity Framework Core, banco de dados e implementação dos repositórios.
- **Api:** Controllers e configuração da aplicação.

## Regras implementadas

- Cadastro de pessoas.
- Listagem de pessoas.
- Remoção de pessoas.
- Ao excluir uma pessoa, todas as suas transações também são removidas.
- Cadastro de receitas e despesas.
- Pessoas menores de 18 anos só podem cadastrar despesas.
- Consulta de receitas, despesas e saldo por pessoa.
- Consulta do total geral.

## Como executar

### API

```
cd src/HomeFinance.Api
dotnet restore
dotnet ef database update --project ../HomeFinance.Infrastructure --startup-project .
dotnet run
```

Depois disso a API ficará disponível em:

```
http://localhost:5121
```

Swagger:

```
http://localhost:5121/swagger
```

### Front-end

```

cd Home-Finance/frontend
npm install
npm run dev
```

O front-end ficará disponível em:

```
http://localhost:5173
```

## Endpoints

| Método | Endpoint |
|--------|----------|
| GET | /api/pessoas |
| POST | /api/pessoas |
| DELETE | /api/pessoas/{id} |
| GET | /api/transacoes |
| POST | /api/transacoes |
| GET | /api/totais |

## Observações

Durante o desenvolvimento procurei organizar o projeto em camadas, separando as regras de negócio dos Controllers. Também utilizei o Entity Framework Core com SQLite para manter os dados persistidos mesmo após fechar a aplicação.

Algumas decisões técnicas que tomei durante o desenvolvimento, e que sei que teriam trade-offs diferentes em um cenário de produção:

- **SQLite:** escolhi por ser simples de configurar e não exigir nenhuma infraestrutura extra para rodar o projeto localmente. Em uma aplicação real, com múltiplos usuários acessando ao mesmo tempo ou rodando em nuvem, um banco como PostgreSQL ou SQL Server seria mais adequado.
- **CORS liberado (`AllowAnyOrigin`):** deixei aberto para facilitar a comunicação entre o front-end e a API durante o desenvolvimento local. Em produção, isso deveria ser restrito a domínios específicos por questão de segurança.
- **Versão do .NET:** utilizei a versão mais recente disponível na minha máquina (.NET 10). Em ambientes corporativos normalmente são utilizadas versões LTS (atualmente a .NET 8), por oferecerem suporte por mais tempo.