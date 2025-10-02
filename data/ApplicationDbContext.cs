using System;
using System.Collections.Generic;
using Inmobiliaria_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Inmobiliaria_API.Data
{
    public partial class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Agentquestionsoperationproperty> Agentquestionsoperationproperties { get; set; }
        public virtual DbSet<Agentquestionstypeproperty> Agentquestionstypeproperties { get; set; }
        public virtual DbSet<Asociado> Asociados { get; set; }
        public virtual DbSet<Canale> Canales { get; set; }
        public virtual DbSet<ChatSession> ChatSessions { get; set; }
        public virtual DbSet<ClientesUrbacor> ClientesUrbacors { get; set; }
        public virtual DbSet<Colaboradore> Colaboradores { get; set; }
        public virtual DbSet<ConsultasMotivo> ConsultasMotivos { get; set; }
        public virtual DbSet<ContactShip> ContactShips { get; set; }
        public virtual DbSet<Currenciesai> Currenciesais { get; set; }
        public virtual DbSet<Document> Documents { get; set; }
        public virtual DbSet<Empresa> Empresas { get; set; }
        public virtual DbSet<Estado> Estados { get; set; }
        public virtual DbSet<Image> Images { get; set; }
        public virtual DbSet<Localitiesai> Localitiesais { get; set; }
        public virtual DbSet<Operationspropertiesai> Operationspropertiesais { get; set; }
        public virtual DbSet<Propertiesai> Propertiesais { get; set; }
        public virtual DbSet<Propertiesimagesai> Propertiesimagesais { get; set; }
        public virtual DbSet<Provincesai> Provincesais { get; set; }
        public virtual DbSet<Reclamo> Reclamos { get; set; }
        public virtual DbSet<ReclamosCategoriasMunicipalidad> ReclamosCategoriasMunicipalidads { get; set; }
        public virtual DbSet<ReclamosMunicipalidad> ReclamosMunicipalidads { get; set; }
        public virtual DbSet<ReclamosSubCategoriasDetalleMunicipalidad> ReclamosSubCategoriasDetalleMunicipalidads { get; set; }
        public virtual DbSet<ReclamosSubCategoriasMunicipalidad> ReclamosSubCategoriasMunicipalidads { get; set; }
        public virtual DbSet<ReclamosTipoUrbacor> ReclamosTipoUrbacors { get; set; }
        public virtual DbSet<ReclamosUrbacor> ReclamosUrbacors { get; set; }
        public virtual DbSet<ResolucionesTipo> ResolucionesTipos { get; set; }
        public virtual DbSet<Servicio> Servicios { get; set; }
        public virtual DbSet<ServiciosAsociado> ServiciosAsociados { get; set; }
        public virtual DbSet<Typespropertiesai> Typespropertiesais { get; set; }
        public virtual DbSet<Zonesai> Zonesais { get; set; }

        // 👇 Ahora la tabla correcta de usuarios (public.usuarios)
        public virtual DbSet<usuarios> Usuarios { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning ⚠️ Mueve el connection string a appsettings.json por seguridad.
            => optionsBuilder.UseNpgsql("Host=aws-0-us-east-1.pooler.supabase.com;Port=5432;Database=postgres;User Id=postgres.zlsfidmtqapntyfrvtpb;Password=Passw0rd.99@@__ABC;SSL Mode=Require;Trust Server Certificate=true;");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ✅ Provincias
            modelBuilder.Entity<Provincesai>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("provincesai_pkey");
                entity.ToTable("provincesai");

                entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
                entity.Property(e => e.Active).HasColumnName("active").HasDefaultValue(true);
            });

            // ✅ Localidades
            modelBuilder.Entity<Localitiesai>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("localitiesai_pkey");
                entity.ToTable("localitiesai");

                entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
                entity.Property(e => e.Active).HasColumnName("active").HasDefaultValue(true);
                entity.Property(e => e.Provinceid).HasColumnName("provinceid");

                entity.HasOne(e => e.Province)
                    .WithMany(p => p.Localitiesais)
                    .HasForeignKey(e => e.Provinceid)
                    .HasConstraintName("fk_localitiesai_provinceid")
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ✅ Zonas
            modelBuilder.Entity<Zonesai>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("zonesai_pkey");
                entity.ToTable("zonesai");

                entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
                entity.Property(e => e.Active).HasColumnName("active").HasDefaultValue(true);
                entity.Property(e => e.Localityid).HasColumnName("localityid");
            });

            // ✅ Propiedades
            modelBuilder.Entity<Propertiesai>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("propertiesai_pkey");
                entity.ToTable("propertiesai");

                entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
                entity.Property(e => e.Detail).HasColumnName("detail");
                entity.Property(e => e.Price).HasColumnName("price");
                entity.Property(e => e.Room).HasColumnName("room");
                entity.Property(e => e.Size).HasColumnName("size");
                entity.Property(e => e.Furnished).HasColumnName("furnished");
                entity.Property(e => e.Pet).HasColumnName("pet");
                entity.Property(e => e.Parking).HasColumnName("parking");
                entity.Property(e => e.Terrace).HasColumnName("terrace");
                entity.Property(e => e.Address).HasColumnName("address");
                entity.Property(e => e.Lat).HasColumnName("lat");
                entity.Property(e => e.Lng).HasColumnName("lng");
                entity.Property(e => e.Whatsapp).HasColumnName("whatsapp");
                entity.Property(e => e.Email).HasColumnName("email");

                entity.Property(e => e.Active)
                    .HasColumnName("active")
                    .HasColumnType("boolean")
                    .HasDefaultValue(true);

                entity.Property(e => e.Zoneid).HasColumnName("zoneid");
                entity.Property(e => e.Typepropertyid).HasColumnName("typepropertyid");
                entity.Property(e => e.Operationpropertyid).HasColumnName("operationpropertyid");
                entity.Property(e => e.Currencyid).HasColumnName("currencyid");

                entity.HasOne(d => d.ZoneNavigation)
                    .WithMany(p => p.Propertiesais)
                    .HasForeignKey(d => d.Zoneid)
                    .HasConstraintName("fk_propertiesai_zoneid");

                entity.HasOne(d => d.TypepropertyNavigation)
                    .WithMany(p => p.Propertiesais)
                    .HasForeignKey(d => d.Typepropertyid)
                    .HasConstraintName("fk_propertiesai_typepropertyid");

                entity.HasOne(d => d.OperationpropertyNavigation)
                    .WithMany(p => p.Propertiesais)
                    .HasForeignKey(d => d.Operationpropertyid)
                    .HasConstraintName("fk_propertiesai_operationpropertyid");

                entity.HasOne(d => d.CurrencyNavigation)
                    .WithMany(p => p.Propertiesais)
                    .HasForeignKey(d => d.Currencyid)
                    .HasConstraintName("fk_propertiesai_currencyid");

                entity.HasMany(e => e.Propertiesimagesais)
                    .WithOne(i => i.Property)
                    .HasForeignKey(i => i.Propertyid)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ✅ Propiedades imágenes
            modelBuilder.Entity<Propertiesimagesai>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("propertiesimagesai_pkey");
                entity.ToTable("propertiesimagesai");

                entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
                entity.Property(e => e.Url).HasColumnName("url");
                entity.Property(e => e.Propertyid).HasColumnName("propertyid");
            });

            // ✅ Tipos de propiedades
            modelBuilder.Entity<Typespropertiesai>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("typespropertiesai_pkey");
                entity.ToTable("typespropertiesai");

                entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
                entity.Property(e => e.Active).HasColumnName("active").HasDefaultValue(true);
            });

            // ✅ Tipos de operaciones
            modelBuilder.Entity<Operationspropertiesai>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("operationspropertiesai_pkey");
                entity.ToTable("operationspropertiesai");

                entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
                entity.Property(e => e.Active).HasColumnName("active").HasDefaultValue(true);
            });

            // ✅ Monedas
            modelBuilder.Entity<Currenciesai>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("currenciesai_pkey");
                entity.ToTable("currenciesai");

                entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
                entity.Property(e => e.Symbol).HasColumnName("symbol");
                entity.Property(e => e.Active).HasColumnName("active").HasDefaultValue(true);
            });

            // ✅ Usuarios (public.usuarios)
            modelBuilder.Entity<usuarios>(entity =>
            {
                entity.ToTable("usuarios"); // esquema público
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Nombre).HasColumnName("nombre");
                entity.Property(e => e.Email).HasColumnName("email");
                entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
                entity.Property(e => e.Rol).HasColumnName("rol");
                entity.Property(e => e.Activo).HasColumnName("activo");
            });
        }
    }
}
