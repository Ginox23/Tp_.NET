# Propuesta TP .NET

## Grupo
### Integrantes
* Pierabella, Franco
* Paulucci, Gino
* Starna, Adolfo



## Tema
### Descripción
El sistema propuesto es una aplicación web destinada a la gestión de turnos médicos para un centro de salud. Permite administrar las atenciones entre pacientes y médicos, facilitando la asignación de turnos según disponibilidad y evitando superposición de horarios. La aplicación contempla distintos tipos de usuarios: los administradores registran a los medicos, visualizan el historial clinico del paciente y verifican los turnos vencidos (no asistidos), los pacientes pueden solicitar turnos y los profesionales acceden a la gestión y visualización de sus turnos y pacientes asignados.
### Modelo de Dominio

El modelo de dominio representa las principales entidades del sistema de gestión de turnos médicos, sus atributos y las relaciones entre ellas. Los usuarios se especializan en pacientes, médicos y administradores. Las atenciones vinculan a los pacientes con los médicos, mientras que cada atención puede incluir varios detalles.

```mermaid
classDiagram
    class Usuario {
        +int IdUsuario
        +string NombreUsuario
        +string Contrasena
        +string Rol
        +string Nombre
        +string Apellido
        +string Telefono
        +bool Activo
    }

    class Paciente {
        +string DireccionPaciente
        +string EmailPaciente
        +string DniPaciente
        +DateTime FechaNacPaciente
        +DateTime FechaAltaPaciente
    }

    class Medico {
        +string NroMatricula
        +int IdEspecialidad
    }

    class Administrador {
    }

    class Especialidad {
        +int IdEspecialidad
        +string NombreEspecialidad
        +string Description
    }

    class Atencion {
        +int IdAtencion
        +int NroIngresoAtencion
        +DateTime FechaAtencion
        +string HoraAtencion
        +EstadoAtencion Estado
        +int IdPaciente
        +int IdMedico
    }

    class DetalleAtencion {
        +int IdDetalleAtencion
        +int IdAtencion
        +string Descripcion
        +int Cantidad
        +decimal PrecioUnitario
        +decimal Subtotal
    }

    class EstadoAtencion {
        <<enumeration>>
        PENDIENTE
        CONFIRMADA
        CANCELADA
    }

    Usuario <|-- Paciente
    Usuario <|-- Medico
    Usuario <|-- Administrador

    Especialidad "1" --> "0..*" Medico : corresponde
    Paciente "1" --> "0..*" Atencion : solicita
    Medico "1" --> "0..*" Atencion : atiende
    Atencion "1" *-- "0..*" DetalleAtencion : contiene
    Atencion --> EstadoAtencion : posee
```

**Aclaraciones:**

- `Usuario` contiene los atributos comunes de autenticación y los datos personales compartidos por los tipos de usuario.
- `Paciente`, `Medico` y `Administrador` heredan de `Usuario`.
- Cada médico debe tener una especialidad.
- Cada atención corresponde a un paciente y a un médico.
- Una atención puede contener varios detalles, que representan conceptos asociados a ella.
- `Subtotal` es un atributo calculado mediante `Cantidad * PrecioUnitario`.
- `EstadoAtencion` define los estados posibles de una atención: `PENDIENTE`, `CONFIRMADA` y `CANCELADA`.
- La herencia se implementa mediante la estrategia TPH de Entity Framework Core, por lo que los tipos de usuario se almacenan en una misma tabla física.
```


## Modelo de Datos

### Descripción

La base de datos del sistema de Turnos Médicos se implementa mediante Entity Framework Core (EF Core) y SQL Server. El acceso a los datos se realiza a través del patrón Repository, utilizado por la capa de servicios.

### Diagrama de tablas y relaciones

```mermaid
erDiagram
    ESPECIALIDADES ||--o{ USUARIOS : "especialidad"
    USUARIOS ||--o{ ATENCIONES : "paciente"
    USUARIOS ||--o{ ATENCIONES : "medico"
    ATENCIONES ||--o{ DETALLE_ATENCION : "contiene"

    USUARIOS {
        int IdUsuario PK
        string NombreUsuario
        string Contrasena
        string Rol
        string Discriminator
        string NroMatricula
        string NombreMedico
        string ApellidoMedico
        string TelefonoMedico
        int IdEspecialidad FK
        string NombrePaciente
        string ApellidoPaciente
        string DireccionPaciente
        string TelefonoPaciente
        string EmailPaciente
        datetime FechaNacPaciente
        string DniPaciente
        datetime FechaAltaPaciente
        string Nombre
        string Apellido
        string Telefono
        boolean Activo
    }

    ESPECIALIDADES {
        int IdEspecialidad PK
        string NombreEspecialidad
        string Description
    }

    ATENCIONES {
        int IdAtencion PK
        datetime FechaAtencion
        string HoraAtencion
        int NroIngresoAtencion
        int IdPaciente FK
        int IdMedico FK
        string Estado
    }

    DETALLE_ATENCION {
        int IdDetalleAtencion PK
        int IdAtencion FK
        string Descripcion
        int Cantidad
        decimal PrecioUnitario
    }
```

**Descripción del modelo de datos**

El modelo de datos representa la estructura de la base de datos del sistema de Turnos Médicos, implementada en SQL Server mediante Entity Framework Core.

La base de datos está compuesta por cuatro tablas principales: `Usuarios`, `Especialidades`, `Atenciones` y `DetalleAtencion`.

La tabla `Usuarios` almacena la información de los pacientes, médicos y administradores mediante la estrategia de herencia TPH (*Table Per Hierarchy*), utilizando el campo `Discriminator` para identificar el tipo de usuario. La tabla `Especialidades` almacena las especialidades médicas y se relaciona con los usuarios que desempeñan el rol de médico.

La tabla `Atenciones` registra los turnos médicos, incluyendo la fecha, hora, número de ingreso, estado y las referencias al paciente y al médico correspondientes. Por su parte, `DetalleAtencion` permite registrar los conceptos asociados a cada atención, junto con su descripción, cantidad y precio unitario.

Las relaciones entre las tablas se establecen mediante claves primarias y foráneas, garantizando la integridad referencial de los datos. Además, la relación entre `Atenciones` y `DetalleAtencion` permite eliminar los detalles asociados cuando se elimina una atención, de acuerdo con la configuración de Entity Framework Core.