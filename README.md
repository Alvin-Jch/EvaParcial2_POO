# Universidad Regional Autónoma de los Andes "Uniandes"
# Sistema de Control de Alquiler de Autos Eva Parcial 2 POOII
## Descripcion

Aplicación de escritorio desarrollada en C# con Windows Forms y Entity Framework Core, que permite gestionar los procesos de alquiler de vehículos de una empresa.
El sistema permite administrar clientes, vehículos, contratos y pagos, además de generar reportes de contratos por cliente.

## Tecnologias utilizadas

- C#
- Windows Forms
- Entity Framework Core 9
- MySQL
- Pomelo.EntityFrameworkCore.MySql
- Visual Studio

## Funcionalidades

### 1. Gestión de clientes
- Registrar clientes.
- Consultar clientes.
- Actualizar información.
- Eliminar clientes, siempre que no tengan contratos asociados.

### 2. Gestión de vehículos
- Registrar vehículos.
- Consultar vehículos.
- Actualizar información.
- Eliminar vehículos, siempre que no tengan contratos asociados.
- Controlar su estado: disponible o alquilado.

### 3. Gestión de contratos
- Registrar contratos de alquiler.
- Seleccionar clientes y vehículos.
- Establecer fechas de inicio y finalización.
- Calcular automáticamente el precio y el total del alquiler.
- Consultar, actualizar y eliminar contratos.

### 4. Gestión de pagos
- Registrar pagos asociados a contratos.
- Consultar pagos.
- Actualizar pagos.
- Eliminar pagos.
- Validar que los pagos no superen el total del contrato.

### 5. Reportes
- Seleccionar un cliente.
- Consultar los contratos asociados.
- Visualizar vehículo, fechas, precio por día, total y estado del contrato.

## Arquitectura del proyecto

El proyecto utiliza una arquitectura organizada en tres capas:

- **Datos:** contiene las entidades, el contexto de Entity Framework Core y las clases encargadas del acceso a la base de datos.
- **Negocio:** contiene los servicios y las validaciones de las operaciones.
- **Presentación:** contiene los formularios Windows Forms y la interfaz de usuario.

## Configuracion de la base de datos

1. Instalar MySQL Server y MySQL Workbench.
2. Ejecutar el script SQL incluido en el repositorio para crear la base de datos y sus tablas.
3. Configurar la cadena de conexión en el proyecto, utilizando los datos correspondientes de tu servidor MySQL.
4. Abrir la solución en Visual Studio.
5. Restaurar los paquetes NuGet.
6. Compilar y ejecutar el proyecto.

## Autor
Alvin Steven Jaramillo Checa

## Video de ejecución
https://uniandeseduec-my.sharepoint.com/:v:/r/personal/alvinjc48_uniandes_edu_ec/_layouts/15/stream.aspx?id=%2Fpersonal%2Falvinjc48_uniandes_edu_ec%2FDocuments%2FPOO%20ll%2FEjecucion%20Eva%20Parcial%202%20Jaramillo.mp4&nav=eyJyZWZlcnJhbEluZm8iOnsicmVmZXJyYWxBcHAiOiJPbmVEcml2ZUZvckJ1c2luZXNzIiwicmVmZXJyYWxBcHBQbGF0Zm9ybSI6IldlYiIsInJlZmVycmFsTW9kZSI6InZpZXciLCJyZWZlcnJhbFZpZXciOiJNeUZpbGVzTGlua0NvcHkifX0&share=cQrk7mT5iSYXS7ZRYVvs0a9pEgUDZJdz94qJe4fXs_rM_6Fiqg