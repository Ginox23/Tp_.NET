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

El siguiente diagrama representa las principales tablas, sus claves primarias (PK), claves foráneas (FK) y relaciones.

```mermaid
erDiagram

    ESPECIALIDADES ||--o{ USUARIOS : "especialidad del medico"
    USUARIOS ||--o{ ATENCIONES : "paciente"
    USUARIOS ||--o{ ATENCIONES : "medico"
    ATENCIONES ||--o{ DETALLE_ATENCION : "contiene"

    USUARIOS {
        int IdUsuario PK
        string NombreUsuario
        string Contrasena
        string Rol
        string Nombre
        string Apellido
        string Telefono
        boolean Activo
        string Discriminator
        string NroMatricula
        int IdEspecialidad FK
        string DireccionPaciente
        string EmailPaciente
        string DniPaciente
        date FechaNacPaciente
        date FechaAltaPaciente
    }

    ESPECIALIDADES {
        int IdEspecialidad PK
        string NombreEspecialidad UK
        string Description
    }

    ATENCIONES {
        int IdAtencion PK
        int NroIngresoAtencion
        datetime FechaAtencion
        string HoraAtencion
        string Estado
        int IdPaciente FK
        int IdMedico FK
    }

    DETALLE_ATENCION {
        int IdDetalleAtencion PK
        int IdAtencion FK
        string Descripcion
        int Cantidad
        decimal PrecioUnitario
    }
```
### Modelo E-R

```mermaid
erDiagram
    USUARIOS ||--o{ ATENCIONES : paciente
    USUARIOS ||--o{ ATENCIONES : medico
    ESPECIALIDADES ||--o{ USUARIOS : especialidad
    ATENCIONES ||--o{ DETALLE_ATENCION : contiene
```

### Descripción de las tablas

#### 1. Usuarios

Almacena la información común de los usuarios del sistema. Se utiliza la estrategia de herencia **TPH (Table-per-Hierarchy)** de Entity Framework Core, por lo que los usuarios de tipo paciente, médico y administrador se almacenan en una misma tabla.

- **PK:** `IdUsuario`.
- Contiene los datos comunes de autenticación, como el nombre de usuario y la contraseña almacenada mediante hash.
- La columna discriminadora permite identificar si el registro corresponde a un paciente, médico o administrador.
- Los atributos específicos de cada tipo de usuario se almacenan en esta misma tabla.

#### 2. Especialidades

Almacena las especialidades médicas disponibles en el sistema.

- **PK:** `IdEspecialidad`.
- Contiene el nombre y la descripción de la especialidad.
- Se relaciona con los médicos que pertenecen a ella.

#### 3. Atenciones

Representa los turnos médicos solicitados por los pacientes y atendidos por los médicos.

- **PK:** `IdAtencion`.
- `NroIngresoAtencion`: número de ingreso asignado a la atención.
- `FechaAtencion` y `HoraAtencion`: fecha y horario del turno.
- `Estado`: estado actual de la atención.
- **FK:** `IdPaciente`, que referencia al usuario correspondiente a un paciente.
- **FK:** `IdMedico`, que referencia al usuario correspondiente a un médico.

Los estados de las atenciones contemplados en el sistema son `PENDIENTE`, `CONFIRMADA` y `CANCELADA`.

#### 4. DetalleAtencion

Almacena los detalles asociados a una atención.

- **PK:** `IdDetalleAtencion`.
- **FK:** `IdAtencion`, que referencia a la atención correspondiente.
- `Descripcion`: descripción del detalle.
- `Cantidad`: cantidad registrada.
- `PrecioUnitario`: precio unitario del detalle.

El subtotal puede calcularse a partir de la cantidad y el precio unitario, según la implementación de la entidad.

### Relaciones y cardinalidades

- **Usuario – Atención (paciente):** un paciente puede solicitar varias atenciones; cada atención tiene un único paciente.
- **Usuario – Atención (médico):** un médico puede atender varias atenciones; cada atención tiene un único médico.
- **Especialidad – Usuario (médico):** una especialidad puede estar asociada a varios médicos; cada médico pertenece a una especialidad.
- **Atención – DetalleAtencion:** una atención puede contener varios detalles; cada detalle pertenece a una única atención.

Las relaciones entre pacientes, médicos y atenciones se implementan mediante claves foráneas. La relación entre `Atencion` y `DetalleAtencion` admite eliminación en cascada de los detalles al eliminar su atención, conforme a la configuración implementada.

### Consideraciones del modelo

- **Herencia TPH:** `Usuario`, `Medico`, `Paciente` y `Administrador` comparten la tabla `Usuarios`. La columna `Discriminator` identifica el tipo de usuario.
- **Atenciones:** cada atención está asociada obligatoriamente a un paciente y a un médico. Las claves foráneas `IdPaciente` e `IdMedico` referencian `Usuarios.IdUsuario`.
- **Detalles de atención:** una atención puede tener varios detalles, y cada detalle pertenece a una única atención. La eliminación de una atención elimina también sus detalles asociados.
- **Subtotal:** se calcula mediante `Cantidad * PrecioUnitario`; no se considera una columna persistida según la propiedad mostrada en el código.
- **Estados:** las atenciones pueden estar `PENDIENTE`, `CONFIRMADA` o `CANCELADA`. El estado se almacena como texto en la base de datos.
- **Integridad referencial:** las relaciones de las atenciones con pacientes y médicos utilizan eliminación restringida, mientras que los detalles se eliminan en cascada.



