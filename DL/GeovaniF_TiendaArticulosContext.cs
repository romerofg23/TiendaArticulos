using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace DL
{
    public partial class GeovaniF_TiendaArticulosContext : DbContext
    {
        public GeovaniF_TiendaArticulosContext()
        {
        }

        public GeovaniF_TiendaArticulosContext(DbContextOptions<GeovaniF_TiendaArticulosContext> options)
            : base(options)
        {
        }

        public virtual DbSet<ArticuloTienda> ArticuloTienda { get; set; }
        public virtual DbSet<Articulos> Articulos { get; set; }
        public virtual DbSet<ClienteArticulo> ClienteArticulo { get; set; }
        public virtual DbSet<ClienteDireccion> ClienteDireccion { get; set; }
        public virtual DbSet<Clientes> Clientes { get; set; }
        public virtual DbSet<Colonia> Colonia { get; set; }
        public virtual DbSet<Direccion> Direccion { get; set; }
        public virtual DbSet<Estado> Estado { get; set; }
        public virtual DbSet<Municipio> Municipio { get; set; }
        public virtual DbSet<Tienda> Tienda { get; set; }
        public virtual DbSet<TiendaDireccion> TiendaDireccion { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
                optionsBuilder.UseSqlServer("Server=.; Database=GeovaniF_TiendaArticulos; TrustServerCertificate=True; User ID=sa; Password=pass@word1;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ArticuloTienda>(entity =>
            {
                entity.HasKey(e => e.IdArticuloTienda)
                    .HasName("PK__Articulo__32EA306A4B7E2E8D");

                entity.HasIndex(e => new { e.IdArticulo, e.IdTienda })
                    .HasName("UQ_ArticuloTienda")
                    .IsUnique();

                entity.Property(e => e.Fecha)
                    .HasColumnType("date")
                    .HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.IdArticuloNavigation)
                    .WithMany(p => p.ArticuloTienda)
                    .HasForeignKey(d => d.IdArticulo)
                    .HasConstraintName("FK_ArticuloTienda_Articulo");

                entity.HasOne(d => d.IdTiendaNavigation)
                    .WithMany(p => p.ArticuloTienda)
                    .HasForeignKey(d => d.IdTienda)
                    .HasConstraintName("FK_ArticuloTienda_Tienda");
            });

            modelBuilder.Entity<Articulos>(entity =>
            {
                entity.HasKey(e => e.IdArticulo)
                    .HasName("PK__Articulo__F8FF5D520BA0D89B");

                entity.HasIndex(e => e.Codigo)
                    .HasName("UQ__Articulo__06370DAC4260664D")
                    .IsUnique();

                entity.Property(e => e.Codigo)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Descripcion).HasMaxLength(255);

                entity.Property(e => e.Imagen).HasMaxLength(255);

                entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");
            });

            modelBuilder.Entity<ClienteArticulo>(entity =>
            {
                entity.HasKey(e => e.IdClienteArticulo)
                    .HasName("PK__ClienteA__97A01AB36072F236");

                entity.Property(e => e.Fecha)
                    .HasColumnType("date")
                    .HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.IdArticuloNavigation)
                    .WithMany(p => p.ClienteArticulo)
                    .HasForeignKey(d => d.IdArticulo)
                    .HasConstraintName("FK_ClienteArticulo_Articulo");

                entity.HasOne(d => d.IdClienteNavigation)
                    .WithMany(p => p.ClienteArticulo)
                    .HasForeignKey(d => d.IdCliente)
                    .HasConstraintName("FK_ClienteArticulo_Cliente");
            });

            modelBuilder.Entity<ClienteDireccion>(entity =>
            {
                entity.HasKey(e => e.IdClienteDireccion)
                    .HasName("PK__ClienteD__51F98B8D5850439A");

                entity.Property(e => e.Tipo)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('Principal')");

                entity.HasOne(d => d.IdClienteNavigation)
                    .WithMany(p => p.ClienteDireccion)
                    .HasForeignKey(d => d.IdCliente)
                    .HasConstraintName("FK_ClienteDireccion_Cliente");

                entity.HasOne(d => d.IdDireccionNavigation)
                    .WithMany(p => p.ClienteDireccion)
                    .HasForeignKey(d => d.IdDireccion)
                    .HasConstraintName("FK_ClienteDireccion_Direccion");
            });

            modelBuilder.Entity<Clientes>(entity =>
            {
                entity.HasKey(e => e.IdCliente)
                    .HasName("PK__Clientes__D5946642EBD6EA98");

                entity.Property(e => e.Apellidos)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<Colonia>(entity =>
            {
                entity.HasKey(e => e.IdColonia)
                    .HasName("PK__Colonia__A1580F6605BB2E8E");

                entity.HasIndex(e => new { e.Nombre, e.IdMunicipio })
                    .HasName("UQ_Colonia")
                    .IsUnique();

                entity.Property(e => e.CodigoPostal).HasMaxLength(10);

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasOne(d => d.IdMunicipioNavigation)
                    .WithMany(p => p.Colonia)
                    .HasForeignKey(d => d.IdMunicipio)
                    .HasConstraintName("FK_Colonia_Municipio");
            });

            modelBuilder.Entity<Direccion>(entity =>
            {
                entity.HasKey(e => e.IdDireccion)
                    .HasName("PK__Direccio__1F8E0C76E45D0775");

                entity.Property(e => e.Calle)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.NumeroExterior).HasMaxLength(20);

                entity.HasOne(d => d.IdColoniaNavigation)
                    .WithMany(p => p.Direccion)
                    .HasForeignKey(d => d.IdColonia)
                    .HasConstraintName("FK_Direccion_Colonia");
            });

            modelBuilder.Entity<Estado>(entity =>
            {
                entity.HasKey(e => e.IdEstado)
                    .HasName("PK__Estado__FBB0EDC10AB717C5");

                entity.HasIndex(e => e.Nombre)
                    .HasName("UQ__Estado__75E3EFCF71085BC9")
                    .IsUnique();

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<Municipio>(entity =>
            {
                entity.HasKey(e => e.IdMunicipio)
                    .HasName("PK__Municipi__6100597812AF0BC1");

                entity.HasIndex(e => new { e.Nombre, e.IdEstado })
                    .HasName("UQ_Municipio")
                    .IsUnique();

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasOne(d => d.IdEstadoNavigation)
                    .WithMany(p => p.Municipio)
                    .HasForeignKey(d => d.IdEstado)
                    .HasConstraintName("FK_Municipio_Estado");
            });

            modelBuilder.Entity<Tienda>(entity =>
            {
                entity.HasKey(e => e.IdTienda)
                    .HasName("PK__Tienda__5A1EB96B272AFEC9");

                entity.Property(e => e.Sucursal)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<TiendaDireccion>(entity =>
            {
                entity.HasKey(e => e.IdTiendaDireccion)
                    .HasName("PK__TiendaDi__DC423BBEFEE3585A");

                entity.HasOne(d => d.IdDireccionNavigation)
                    .WithMany(p => p.TiendaDireccion)
                    .HasForeignKey(d => d.IdDireccion)
                    .HasConstraintName("FK_TiendaDireccion_Direccion");

                entity.HasOne(d => d.IdTiendaNavigation)
                    .WithMany(p => p.TiendaDireccion)
                    .HasForeignKey(d => d.IdTienda)
                    .HasConstraintName("FK_TiendaDireccion_Tienda");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
