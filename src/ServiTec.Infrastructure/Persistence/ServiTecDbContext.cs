using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using ServiTec.Domain.Entities;

namespace ServiTec.Infrastructure.Persistence;

public class ServiTecDbContext : DbContext
{
    public ServiTecDbContext(DbContextOptions<ServiTecDbContext> options) : base(options)
    {
    }

    public DbSet<Hotel> Hoteles => Set<Hotel>();
    public DbSet<Equipo> Equipos => Set<Equipo>();
    public DbSet<AireAcondicionado> AiresAcondicionados => Set<AireAcondicionado>();
    public DbSet<Caldera> Calderas => Set<Caldera>();
    public DbSet<Ascensor> Ascensores => Set<Ascensor>();
    public DbSet<CamaraFrigorifica> CamarasFrigorificas => Set<CamaraFrigorifica>();
    public DbSet<PlantaElectrica> PlantasElectricas => Set<PlantaElectrica>();
    public DbSet<Tecnico> Tecnicos => Set<Tecnico>();
    public DbSet<CertificacionTecnico> CertificacionesTecnicos => Set<CertificacionTecnico>();
    public DbSet<Repuesto> Repuestos => Set<Repuesto>();
    public DbSet<OrdenTrabajo> OrdenesTrabajo => Set<OrdenTrabajo>();
    public DbSet<OrdenRepuesto> OrdenesRepuestos => Set<OrdenRepuesto>();
    public DbSet<NotificacionHotel> NotificacionesHoteles => Set<NotificacionHotel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Hotel>(entity =>
        {
            entity.ToTable("Hoteles");
            entity.HasKey(h => h.Id);
            entity.Property(h => h.Nombre).IsRequired().HasMaxLength(150);
            entity.Property(h => h.Direccion).IsRequired().HasMaxLength(250);
            entity.Property(h => h.EmailContacto).IsRequired().HasMaxLength(150);
            entity.Property(h => h.Contrato).IsRequired();
            entity.Navigation(h => h.Equipos).UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<Equipo>(entity =>
        {
            entity.ToTable("Equipos");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.NumeroSerie).IsRequired().HasMaxLength(60);
            entity.HasIndex(e => e.NumeroSerie).IsUnique();
            entity.Property(e => e.Marca).IsRequired().HasMaxLength(80);
            entity.Property(e => e.UbicacionHotel).IsRequired().HasMaxLength(120);
            entity.Property(e => e.FechaInstalacion).IsRequired();

            entity.HasOne(e => e.Hotel)
                .WithMany(h => h.Equipos)
                .HasForeignKey(e => e.HotelId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasDiscriminator<string>("TipoEquipo")
                .HasValue<AireAcondicionado>("AireAcondicionado")
                .HasValue<Caldera>("Caldera")
                .HasValue<Ascensor>("Ascensor")
                .HasValue<CamaraFrigorifica>("CamaraFrigorifica")
                .HasValue<PlantaElectrica>("PlantaElectrica");
        });

        modelBuilder.Entity<AireAcondicionado>(entity =>
        {
            entity.Property(a => a.CapacidadBtu).IsRequired();
            entity.Property(a => a.UbicacionOperativa).IsRequired();
            entity.Property(a => a.MotivoTrasladoActual).HasMaxLength(200);
        });

        modelBuilder.Entity<Caldera>(entity =>
        {
            entity.Property(c => c.PresionMaximaBar).HasConversion<double>().IsRequired();
        });

        modelBuilder.Entity<Ascensor>(entity =>
        {
            entity.Property(a => a.NumeroParadas).IsRequired();
        });

        modelBuilder.Entity<CamaraFrigorifica>(entity =>
        {
            entity.Property(c => c.TemperaturaObjetivoCelsius).HasConversion<double>().IsRequired();
            entity.Property(c => c.UltimaTemperaturaRegistrada).HasConversion<double?>();
        });

        modelBuilder.Entity<PlantaElectrica>(entity =>
        {
            entity.Property(p => p.PotenciaKva).HasConversion<double>().IsRequired();
        });

        modelBuilder.Entity<Tecnico>(entity =>
        {
            entity.ToTable("Tecnicos");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.NombreCompleto).IsRequired().HasMaxLength(120);
            entity.Property(t => t.Especialidad).IsRequired().HasMaxLength(100);
            entity.Property(t => t.Telefono).IsRequired().HasMaxLength(30);
            entity.Navigation(t => t.Certificaciones).UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<CertificacionTecnico>(entity =>
        {
            entity.ToTable("CertificacionesTecnicos");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.CodigoCertificacion).IsRequired().HasMaxLength(50);
            entity.Property(c => c.NombreCertificacion).IsRequired().HasMaxLength(120);
            entity.HasOne<Tecnico>()
                .WithMany(t => t.Certificaciones)
                .HasForeignKey(c => c.TecnicoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Repuesto>(entity =>
        {
            entity.ToTable("Repuestos");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Codigo).IsRequired().HasMaxLength(40);
            entity.HasIndex(r => r.Codigo).IsUnique();
            entity.Property(r => r.Nombre).IsRequired().HasMaxLength(140);
            entity.Property(r => r.PrecioUnitario).HasConversion<double>().IsRequired();
        });

        modelBuilder.Entity<OrdenTrabajo>(entity =>
        {
            entity.ToTable("OrdenesTrabajo");
            entity.HasKey(o => o.Id);
            entity.Property(o => o.CodigoOrden).IsRequired().HasMaxLength(30);
            entity.HasIndex(o => o.CodigoOrden).IsUnique();
            entity.Property(o => o.Descripcion).IsRequired().HasMaxLength(500);
            entity.Property(o => o.NotasCierre).HasMaxLength(500);
            entity.Property(o => o.HorasTrabajadas).HasConversion<double>();
            entity.Property(o => o.TemperaturaRegistradaAlCerrar).HasConversion<double?>();

            entity.HasIndex(o => new { o.Estado, o.FechaLimite });
            entity.HasIndex(o => new { o.TipoMantenimiento, o.EquipoId });
            entity.HasIndex(o => new { o.Estado, o.FechaCierre, o.TecnicoId });

            entity.HasOne(o => o.Equipo)
                .WithMany()
                .HasForeignKey(o => o.EquipoId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(o => o.Tecnico)
                .WithMany()
                .HasForeignKey(o => o.TecnicoId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Navigation(o => o.RepuestosUsados).UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<OrdenRepuesto>(entity =>
        {
            entity.ToTable("OrdenesRepuestos");
            entity.HasKey(or => or.Id);
            entity.Property(or => or.PrecioUnitarioAplicado).HasConversion<double>().IsRequired();
            entity.HasIndex(or => new { or.OrdenTrabajoId, or.RepuestoId });

            entity.HasOne(or => or.OrdenTrabajo)
                .WithMany(o => o.RepuestosUsados)
                .HasForeignKey(or => or.OrdenTrabajoId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(or => or.Repuesto)
                .WithMany()
                .HasForeignKey(or => or.RepuestoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<NotificacionHotel>(entity =>
        {
            entity.ToTable("NotificacionesHoteles");
            entity.HasKey(n => n.Id);
            entity.Property(n => n.DestinatarioEmail).IsRequired().HasMaxLength(150);
            entity.Property(n => n.Asunto).IsRequired().HasMaxLength(200);
            entity.Property(n => n.Mensaje).IsRequired().HasMaxLength(1000);
            entity.HasIndex(n => n.FechaEnvio);
        });
    }
}

/// <summary>
/// Fábrica en tiempo de diseño para ejecutar migraciones con 'dotnet ef'.
/// </summary>
public sealed class ServiTecDbContextFactory : IDesignTimeDbContextFactory<ServiTecDbContext>
{
    public ServiTecDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ServiTecDbContext>();
        optionsBuilder.UseSqlite("Data Source=servitec_caribe.db");
        return new ServiTecDbContext(optionsBuilder.Options);
    }
}
