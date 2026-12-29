IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229041048_InitialCreate'
)
BEGIN
    CREATE TABLE [Cliente] (
        [CodCliente] int NOT NULL IDENTITY,
        [CNPJ] varchar(14) NOT NULL,
        [Nome] nvarchar(150) NOT NULL,
        [Email] nvarchar(150) NOT NULL,
        [DataCadastro] datetime2 NOT NULL DEFAULT (GETUTCDATE()),
        CONSTRAINT [PK_Cliente] PRIMARY KEY ([CodCliente])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229041048_InitialCreate'
)
BEGIN
    CREATE TABLE [Produto] (
        [CodProduto] int NOT NULL IDENTITY,
        [Nome] nvarchar(150) NOT NULL,
        [Preco] decimal(18,2) NOT NULL,
        [Estoque] int NOT NULL,
        CONSTRAINT [PK_Produto] PRIMARY KEY ([CodProduto])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229041048_InitialCreate'
)
BEGIN
    CREATE TABLE [Pedido] (
        [CodPedido] int NOT NULL IDENTITY,
        [CodCliente] int NOT NULL,
        [DataPedido] datetime2 NOT NULL DEFAULT (GETUTCDATE()),
        [ValorTotal] decimal(18,2) NOT NULL DEFAULT 0.0,
        CONSTRAINT [PK_Pedido] PRIMARY KEY ([CodPedido]),
        CONSTRAINT [FK_Pedido_Cliente_CodCliente] FOREIGN KEY ([CodCliente]) REFERENCES [Cliente] ([CodCliente]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229041048_InitialCreate'
)
BEGIN
    CREATE TABLE [ItensPedido] (
        [CodPedido] int NOT NULL,
        [CodProduto] int NOT NULL,
        [Quantidade] int NOT NULL,
        [PrecoUnitario] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_ItensPedido] PRIMARY KEY ([CodPedido], [CodProduto]),
        CONSTRAINT [FK_ItensPedido_Pedido_CodPedido] FOREIGN KEY ([CodPedido]) REFERENCES [Pedido] ([CodPedido]) ON DELETE CASCADE,
        CONSTRAINT [FK_ItensPedido_Produto_CodProduto] FOREIGN KEY ([CodProduto]) REFERENCES [Produto] ([CodProduto]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229041048_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CodCliente', N'CNPJ', N'DataCadastro', N'Email', N'Nome') AND [object_id] = OBJECT_ID(N'[Cliente]'))
        SET IDENTITY_INSERT [Cliente] ON;
    EXEC(N'INSERT INTO [Cliente] ([CodCliente], [CNPJ], [DataCadastro], [Email], [Nome])
    VALUES (1, ''12345678000199'', ''2026-12-29T00:00:00.0000000Z'', N''joao.silva@email.com'', N''João da Silva'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CodCliente', N'CNPJ', N'DataCadastro', N'Email', N'Nome') AND [object_id] = OBJECT_ID(N'[Cliente]'))
        SET IDENTITY_INSERT [Cliente] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229041048_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CodProduto', N'Estoque', N'Nome', N'Preco') AND [object_id] = OBJECT_ID(N'[Produto]'))
        SET IDENTITY_INSERT [Produto] ON;
    EXEC(N'INSERT INTO [Produto] ([CodProduto], [Estoque], [Nome], [Preco])
    VALUES (1, 5, N''Monitor LED 24"'', 899.9),
    (2, 0, N''Teclado USB'', 79.9),
    (3, 10, N''Mouse Sem Fio'', 119.5)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CodProduto', N'Estoque', N'Nome', N'Preco') AND [object_id] = OBJECT_ID(N'[Produto]'))
        SET IDENTITY_INSERT [Produto] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229041048_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Cliente_CNPJ] ON [Cliente] ([CNPJ]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229041048_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ItensPedido_CodProduto] ON [ItensPedido] ([CodProduto]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229041048_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Pedido_CodCliente] ON [Pedido] ([CodCliente]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229041048_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261229041048_InitialCreate', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229043747_AddCheckConstraintsAndFixSeed'
)
BEGIN
    EXEC(N'UPDATE [Cliente] SET [CNPJ] = ''12345678000195''
    WHERE [CodCliente] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229043747_AddCheckConstraintsAndFixSeed'
)
BEGIN
    EXEC(N'ALTER TABLE [Produto] ADD CONSTRAINT [CK_Produtos_Estoque_NaoNegativo] CHECK ([Estoque] >= 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229043747_AddCheckConstraintsAndFixSeed'
)
BEGIN
    EXEC(N'ALTER TABLE [Produto] ADD CONSTRAINT [CK_Produtos_Preco_Positivo] CHECK ([Preco] > 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229043747_AddCheckConstraintsAndFixSeed'
)
BEGIN
    EXEC(N'ALTER TABLE [ItensPedido] ADD CONSTRAINT [CK_ItensPedido_PrecoUnitario_Positivo] CHECK ([PrecoUnitario] > 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229043747_AddCheckConstraintsAndFixSeed'
)
BEGIN
    EXEC(N'ALTER TABLE [ItensPedido] ADD CONSTRAINT [CK_ItensPedido_Quantidade_Positiva] CHECK ([Quantidade] > 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229043747_AddCheckConstraintsAndFixSeed'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261229043747_AddCheckConstraintsAndFixSeed', N'10.0.16');
END;

COMMIT;
GO

