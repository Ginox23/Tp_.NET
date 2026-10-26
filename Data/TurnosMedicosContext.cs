using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Data
{
        // Contexto principal de Entity Framework Core
        public class TurnosMedicosContext : DbContext
        {
            // Representa la tabla Usuarios
            public DbSet<Usuario> Usuarios { get; set; }

            // Representa la tabla Especialidades
            public DbSet<Especialidad> Especialidades { get; set; }

            // Representa la tabla Medicos
            public DbSet<Medico> Medicos { get; set; }

            // Representa la tabla Pacientes
            public DbSet<Paciente> Pacientes { get; set; }

            // Representa la tabla Administradores
            public DbSet<Administrador> Administradores { get; set; }

            // Representa la tabla Atenciones
            public DbSet<Atencion> Atenciones { get; set; }

            // Constructor del contexto
            public TurnosMedicosContext(DbContextOptions<TurnosMedicosContext> options)
                : base(options)
            {
                // Crea la base de datos si todavía no existe
                // Database.EnsureCreated();
            }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Configuración de la clase base Usuario (TPH)
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(e => e.IdUsuario);

                entity.Property(e => e.IdUsuario)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.NombreUsuario)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Contrasena)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Rol)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Apellido)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Telefono)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.Property(e => e.Activo)
                    .IsRequired()
                    .HasDefaultValue(true);

                entity.HasDiscriminator<string>("Discriminator")
                    .HasValue<Usuario>("Usuario")
                    .HasValue<Medico>("Medico")
                    .HasValue<Paciente>("Paciente")
                    .HasValue<Administrador>("Admin");
            });

            // Configuración de la entidad Especialidad
            modelBuilder.Entity<Especialidad>(entity =>
            {
                entity.HasKey(e => e.IdEspecialidad);

                entity.Property(e => e.IdEspecialidad)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.NombreEspecialidad)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(e => e.NombreEspecialidad)
                    .IsUnique();

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500);
            });

            // Configuración de la entidad Medico
            modelBuilder.Entity<Medico>(entity =>
            {
                entity.HasIndex(e => e.NroMatricula)
                    .IsUnique();

                entity.Property(e => e.NroMatricula)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Ignore(e => e.NombreMedico);
                entity.Ignore(e => e.ApellidoMedico);
                entity.Ignore(e => e.TelefonoMedico);

                entity.HasOne(e => e.Especialidad)
                    .WithMany()
                    .HasForeignKey(e => e.IdEspecialidad)
                    .IsRequired();
            });

            // Configuración de la entidad Paciente
            modelBuilder.Entity<Paciente>(entity =>
            {
                entity.Ignore(e => e.NombrePaciente);
                entity.Ignore(e => e.ApellidoPaciente);
                entity.Ignore(e => e.TelefonoPaciente);
                entity.Ignore(e => e.IdPaciente);

                entity.Property(e => e.DireccionPaciente)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.EmailPaciente)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(e => e.EmailPaciente)
                    .IsUnique();

                entity.Property(e => e.DniPaciente)
                    .IsRequired()
                    .HasMaxLength(8);

                entity.HasIndex(e => e.DniPaciente)
                    .IsUnique();

                entity.Property(e => e.FechaNacPaciente)
                    .IsRequired();

                entity.Property(e => e.FechaAltaPaciente)
                    .IsRequired();
            });

            // Configuración de la entidad Atencion
            modelBuilder.Entity<Atencion>(entity =>
            {
                entity.HasKey(e => e.IdAtencion);

                entity.Property(e => e.IdAtencion)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.FechaAtencion)
                    .IsRequired();

                entity.Property(e => e.HoraAtencion)
                    .IsRequired()
                    .HasMaxLength(8);

                entity.Property(e => e.NroIngresoAtencion)
                    .IsRequired();

                entity.Property(e => e.Estado)
                    .IsRequired()
                    .HasConversion<string>();

                entity.HasOne(e => e.Paciente)
                    .WithMany()
                    .HasForeignKey(e => e.IdPaciente)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();

                // Relación explícita con la clave principal de Medico
                entity.HasOne(e => e.Medico)
                    .WithMany()
                    .HasForeignKey(e => e.IdMedico)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();
            });
            modelBuilder.Entity<DetalleAtencion>(entity =>
            {
                entity.HasKey(e => e.IdDetalleAtencion);

                entity.Property(e => e.IdDetalleAtencion)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Descripcion)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Cantidad)
                    .IsRequired();

                entity.Property(e => e.PrecioUnitario)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)");

                entity.HasOne(e => e.Atencion)
                    .WithMany()
                    .HasForeignKey(e => e.IdAtencion)
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Verifica si el contexto todavía no fue configurado.
            // Si ya fue configurado desde otro lugar, no hacemos nada.
            if (!optionsBuilder.IsConfigured)
            {
                // Permite leer la configuración almacenada en appsettings.json.
                var configuration = new ConfigurationBuilder()

                    // Indica que appsettings.json se buscará en la carpeta
                    // desde donde se está ejecutando la aplicación.
                    .SetBasePath(Directory.GetCurrentDirectory())

                    // Carga el archivo appsettings.json.
                    // optional: false significa que el archivo es obligatorio.
                    // reloadOnChange: true permite detectar cambios en el archivo.
                    .AddJsonFile(
                        "appsettings.json",
                        optional: false,
                        reloadOnChange: true)

                    // Construye la configuración para poder utilizarla.
                    .Build();

                // Obtiene la cadena de conexión llamada "DefaultConnection"
                // definida dentro de appsettings.json.
                string connectionString =
                    configuration.GetConnectionString("DefaultConnection") ?? "";

                // Le indica a Entity Framework Core que utilizará SQL Server
                // con la cadena de conexión obtenida anteriormente.
                optionsBuilder.UseSqlServer(connectionString);
            }
        }
    }
}
