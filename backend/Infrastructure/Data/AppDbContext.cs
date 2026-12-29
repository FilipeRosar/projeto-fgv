using System;
using System.Collections.Generic;
using System.Text;
using FgvVendas.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FgvVendas.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Produto> Produtos => Set<Produto>();
        public DbSet<Pedido> Pedidos => Set<Pedido>();
        public DbSet<ItensPedido> ItensPedidos => Set<ItensPedido>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cliente>(e =>
            {
                e.ToTable("Cliente");
                e.HasKey(c => c.CodCliente);
                e.Property(c => c.CNPJ).HasMaxLength(14).IsUnicode(false).IsRequired();
                e.HasIndex(c => c.CNPJ).IsUnique();
                e.Property(c => c.Nome).HasMaxLength(150).IsRequired();
                e.Property(c => c.Email).HasMaxLength(150).IsRequired();
                e.Property(c => c.DataCadastro).HasDefaultValueSql("GETUTCDATE()");

                e.HasData(new Cliente
                {
                    CodCliente = 1,
                    CNPJ = "12345678000195",
                    Nome = "João da Silva",
                    Email = "joao.silva@email.com",
                    DataCadastro = new DateTime(
        2026, 12, 29, 0, 0, 0, DateTimeKind.Utc)
                });

            });

            modelBuilder.Entity<Produto>(e =>
            {
                e.ToTable("Produto", t =>
                {
                    t.HasCheckConstraint("CK_Produtos_Estoque_NaoNegativo", "[Estoque] >= 0");
                    t.HasCheckConstraint("CK_Produtos_Preco_Positivo", "[Preco] > 0");
                });
                e.HasKey(p => p.CodProduto);
                e.Property(p => p.Nome).HasMaxLength(150).IsRequired();
                e.Property(p => p.Preco).HasColumnType("decimal(18,2)").IsRequired();

                e.Property(p => p.Estoque).IsRequired();

                e.HasData(
                    new Produto
                    {
                        CodProduto = 1,
                        Nome = "Monitor LED 24\"",
                        Preco = 899.90m,
                        Estoque = 5
                    },
                    new Produto
                    {
                        CodProduto = 2,
                        Nome = "Teclado USB",
                        Preco = 79.90m,
                        Estoque = 0
                    },
                    new Produto
                    {
                        CodProduto = 3,
                        Nome = "Mouse Sem Fio",
                        Preco = 119.50m,
                        Estoque = 10
                    }
            );
            });

            modelBuilder.Entity<Pedido>(e =>
            {
                e.ToTable("Pedido");
                e.HasKey(p => p.CodPedido);
                e.Property(p => p.DataPedido).HasDefaultValueSql("GETUTCDATE()");
                e.Property(p => p.ValorTotal).HasColumnType("decimal(18,2)").IsRequired().HasDefaultValue(0);

                e.HasOne(p => p.cliente)
                .WithMany(c => c.Pedidos)
                .HasForeignKey(p => p.CodCliente)
                .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<ItensPedido>(e =>
            {
                e.ToTable("ItensPedido", t =>
                {
                    t.HasCheckConstraint("CK_ItensPedido_Quantidade_Positiva", "[Quantidade] > 0");
                    t.HasCheckConstraint("CK_ItensPedido_PrecoUnitario_Positivo", "[PrecoUnitario] > 0");
                });
                e.HasKey(i => new { i.CodPedido, i.CodProduto });
                e.Property(i => i.Quantidade).IsRequired();
                e.Property(i => i.PrecoUnitario).HasColumnType("decimal(18,2)").IsRequired();

                e.HasOne(i => i.Pedido)
                 .WithMany(p => p.Items)
                 .HasForeignKey(i => i.CodPedido)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(i => i.Produto)
                 .WithMany(p => p.ItensPedidos)
                 .HasForeignKey(i => i.CodProduto)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}

