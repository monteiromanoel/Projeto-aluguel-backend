using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets para as entidades
        public DbSet<User> Users { get; set; }
        public DbSet<Property> Properties { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<ContractTemplate> ContractTemplates { get; set; }
        public DbSet<ContractTemplateVersion> ContractTemplateVersions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração da entidade User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Document).IsRequired().HasMaxLength(20);
                entity.Property(e => e.UserType).IsRequired();
                entity.HasOne(u => u.Address)
                    .WithMany()
                    .HasForeignKey(u => u.AddressId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.SetNull);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();

                entity.HasIndex(e => e.Document).IsUnique();
            });

            // Configuração da entidade Property
            modelBuilder.Entity<Property>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Description).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.LandlordId).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();
                entity.Property(e => e.PropertyType).IsRequired();
                entity.Property(e => e.CondoFee).HasColumnType("decimal(18,2)");
                entity.Property(e => e.PropertyTax).HasColumnType("decimal(18,2)");

                // Relacionamento com User (Landlord)
                entity.HasOne(p => p.Landlord)
                    .WithMany()
                    .HasForeignKey(p => p.LandlordId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Relacionamento com Address (Address)
                entity.HasOne(p => p.Address)
                    .WithMany()
                    .HasForeignKey(p => p.AddressId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Configuração para ImagesUrl (List<string>)
                entity.Property(e => e.ImagesUrl)
                    .HasConversion(
                        v => string.Join(',', v),
                        v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                    )
                    .Metadata.SetValueComparer(new ValueComparer<List<string>>(
                        (c1, c2) => c1 != null && c2 != null && c1.SequenceEqual(c2),
                        c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v != null ? v.GetHashCode() : 0)),
                        c => c.ToList()
                    ));
            });

            // Configuração da entidade de template de contratos
            modelBuilder.Entity<ContractTemplate>()
                .HasMany(t => t.Versions)
                .WithOne(v => v.Template)
                .HasForeignKey(v => v.ContractTemplateId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuração da entidade Contract
            modelBuilder.Entity<Contract>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PropertyId).IsRequired();
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.StartDate).IsRequired();
                entity.Property(e => e.EndDate).IsRequired();
                entity.Property(e => e.ContractTime).IsRequired();
                entity.Property(e => e.MonthlyRent).IsRequired().HasColumnType("decimal(18,2)");
                entity.Property(e => e.DepositAmount).IsRequired().HasColumnType("decimal(18,2)");
                entity.Property(e => e.IsActive).IsRequired();
                entity.Property(e => e.Version).IsRequired();
                entity.Property(e => e.PaymentDueDay).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();

                // Relacionamento com Property
                entity.HasOne(c => c.Property)
                    .WithMany()
                    .HasForeignKey(c => c.PropertyId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Relacionamento com User (Tenant)
                entity.HasOne(c => c.Tenant)
                    .WithMany()
                    .HasForeignKey(c => c.TenantId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.TemplateVersion)
                    .WithMany()
                    .HasForeignKey(c => c.ContractTemplateVersionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuração da entidade Payment
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ContractId).IsRequired();
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.PaymentDate).IsRequired();
                entity.Property(e => e.DueDate).IsRequired();
                entity.Property(e => e.Amount).IsRequired().HasColumnType("decimal(18,2)");
                entity.Property(e => e.LateFee).HasColumnType("decimal(18,2)");
                entity.Property(e => e.IsPaid).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();

                // Relacionamento com Contract
                entity.HasOne<Contract>()
                    .WithMany()
                    .HasForeignKey(e => e.ContractId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Relacionamento com User (Tenant)
                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(e => e.TenantId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuração da entidade Address (Value Object como entidade separada)
            modelBuilder.Entity<Address>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Street).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Number).IsRequired();
                entity.Property(e => e.District).IsRequired().HasMaxLength(100);
                entity.Property(e => e.City).IsRequired().HasMaxLength(100);
                entity.Property(e => e.State).IsRequired().HasMaxLength(2);
                entity.Property(e => e.ZipCode).IsRequired().HasMaxLength(10);
                entity.Property(e => e.Complement).HasMaxLength(200);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();
            });

            // Configuração da entidade Contact
            modelBuilder.Entity<Contact>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ContactType).IsRequired();
                entity.Property(e => e.ContactValue).IsRequired().HasMaxLength(100);
                entity.Property(e => e.UserId).IsRequired();
                entity.HasOne<User>()
                    .WithMany(u => u.Contacts)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.Property(e => e.IsPrimary).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();
            });

        }
    }
}
