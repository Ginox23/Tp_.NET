using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Data
{
        // Contexto principal de Entity Framework Core
        public class TurnosMedicosContext : DbContext
        {
            // Representa la tabla Especialidades
            public DbSet<Especialidad> Especialidades { get; set; }

            // Representa la tabla Medicos
            public DbSet<Medico> Medicos { get; set; }

            // Representa la tabla Pacientes
            public DbSet<Paciente> Pacientes { get; set; }

            // Representa la tabla Atenciones
            public DbSet<Atencion> Atenciones { get; set; }

            // Constructor del contexto
            public TurnosMedicosContext(DbContextOptions<TurnosMedicosContext> options)
                : base(options)
            {
                // Crea la base de datos si todavía no existe
                Database.EnsureCreated();
            }
            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                // Configuración de la entidad Especialidad
                modelBuilder.Entity<Especialidad>(entity =>
                {
                    // Clave primaria
                    entity.HasKey(e => e.IdEspecialidad);

                    // El ID es generado automáticamente por la base de datos
                    entity.Property(e => e.IdEspecialidad)
                        .ValueGeneratedOnAdd();

                    // Nombre obligatorio y con máximo de 100 caracteres
                    entity.Property(e => e.NombreEspecialidad)
                        .IsRequired()
                        .HasMaxLength(100);

                    // No permite dos especialidades con el mismo nombre
                    entity.HasIndex(e => e.NombreEspecialidad)
                        .IsUnique();
                   
                    entity.Property(e => e.Description)
                        .IsRequired()
                        .HasMaxLength(500);

                });
                // Configuración de la entidad Medico
                modelBuilder.Entity<Medico>(entity =>
                {
                    // Clave primaria
                    entity.HasKey(e => e.NroMatricula);

                    // Matrícula obligatoria y con máximo de 50 caracteres
                    entity.Property(e => e.NroMatricula)
                        .IsRequired()
                        .HasMaxLength(50);

                    // Nombre obligatorio
                    entity.Property(e => e.NombreMedico)
                        .IsRequired()
                        .HasMaxLength(100);

                    // Apellido obligatorio
                    entity.Property(e => e.ApellidoMedico)
                        .IsRequired()
                        .HasMaxLength(100);

                    // Teléfono obligatorio
                    entity.Property(e => e.TelefonoMedico)
                        .IsRequired()
                        .HasMaxLength(30);

                    // Relación: cada médico tiene una especialidad -> HasOne
                    // y una especialidad puede tener muchos médicos -> WithMany
                    // En medicos hay una columna "IdEspecialidad" que es la FK
                    // que hace referencia a su especialidad. 
                    entity.HasOne(e => e.Especialidad)
                        .WithMany()
                        .HasForeignKey(e => e.IdEspecialidad)
                        .IsRequired();
                    // notar que no hacemos que "Especialidad" sea una Property
                    // es decir, no tiene columna en la base de datos.
                });

            modelBuilder.Entity<Paciente>(entity =>
            {
                entity.HasKey(e => e.IdPaciente);

                entity.Property(e => e.IdPaciente)
                    .ValueGeneratedOnAdd();
                // Este valor lo genera automáticamente la base de datos cuando se agrega un nuevo registro

                entity.Property(e => e.NombrePaciente)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.ApellidoPaciente)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.DireccionPaciente)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.TelefonoPaciente)
                    .IsRequired()
                    .HasMaxLength(15);

                entity.Property(e => e.EmailPaciente)
                    .IsRequired()
                    .HasMaxLength(100);
                // En Property no se pone .IsUnique, va en HasIndex.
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

                entity.HasOne(e => e.Paciente)
                    .WithMany()
                    .HasForeignKey(e => e.IdPaciente)
                    .IsRequired();

                entity.HasOne(e => e.Medico)
                    .WithMany()
                    .HasForeignKey(e => e.NroMatricula)
                    .IsRequired();
                // .HasOne: a que objeto hago referencia, y luego en la foreign key pongo a que atributo. 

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
                    configuration.GetConnectionString("DefaultConnection");

                // Le indica a Entity Framework Core que utilizará SQL Server
                // con la cadena de conexión obtenida anteriormente.
                optionsBuilder.UseSqlServer(connectionString);
            }
        }
    }
}