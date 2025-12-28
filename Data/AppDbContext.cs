using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Core.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ============================
            // ENTIDADE CLIENTE
            // ============================
            modelBuilder.Entity<Cliente>(entity =>
            {
                // Chave primária
                entity.HasKey(c => c.IdCliente);

                // Nome do cliente
                entity.Property(c => c.NmCliente)
                      .IsRequired()
                      .HasMaxLength(200);

                // Status
                entity.Property(c => c.Ativo)
                      .IsRequired();

                // ============================
                // VALUE OBJECT: EMAIL
                // ============================
                entity.OwnsOne(c => c.EmailCliente, email =>
                {
                    email.Property(e => e.Endereco)
                         .HasColumnName("EmailEndereco")
                         .IsRequired()
                         .HasMaxLength(100);

                    email.Property(e => e.Provedor)
                         .HasColumnName("EmailProvedor")
                         .IsRequired()
                         .HasMaxLength(100);
                });

                // ============================
                // VALUE OBJECT: TELEFONE
                // ============================
                entity.OwnsOne(c => c.TelefoneCliente, telefone =>
                {
                    telefone.Property(t => t.NrTelefone)
                            .HasColumnName("Telefone")
                            .IsRequired()
                            .HasMaxLength(20);
                });

                // ============================
                // VALUE OBJECT: DOCUMENTO
                // ============================
                entity.OwnsOne(c => c.DocumentoCliente, documento =>
                {
                    documento.Property(d => d.TipoPessoa)
                             .HasColumnName("TipoPessoa")
                             .IsRequired();

                    documento.Property(d => d.CPF)
                             .HasColumnName("CPF")
                             .HasMaxLength(11);

                    documento.Property(d => d.CNPJ)
                             .HasColumnName("CNPJ")
                             .HasMaxLength(14);

                    documento.HasIndex(d => d.CPF)
                             .IsUnique()
                             .HasFilter("[CPF] IS NOT NULL");

                    documento.HasIndex(d => d.CNPJ)
                             .IsUnique()
                             .HasFilter("[CNPJ] IS NOT NULL");
                });
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
