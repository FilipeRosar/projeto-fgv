# FGV Vendas

- `backend/` contém a solução .NET com Domain, Application, Infrastructure e API.
- `backend/Tests/` está reservado para testes.
- `frontend/` está reservado para Next.js com Tailwind CSS.
- `database/` está reservado para scripts do SQL Server.

## Desenvolvimento local

Compile com `dotnet build backend/FgvVendas.slnx` e execute a API com `dotnet run --project backend/API`.

Para iniciar o SQL Server Developer, defina a variável de ambiente `MSSQL_SA_PASSWORD` com uma senha forte e execute `docker compose up -d`. O servidor fica disponível em `localhost,1433` com o usuário `sa`. Use `docker compose down` para encerrar e preservar os dados no volume.
