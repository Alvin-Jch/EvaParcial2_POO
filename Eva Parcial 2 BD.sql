
CREATE DATABASE if not EXISTS db_alquiler_autos;

USE db_alquiler_autos;

-- Tabla de clientes

CREATE TABLE Clientes (
    IdCliente INT AUTO_INCREMENT PRIMARY KEY,
    Cedula VARCHAR(15) NOT NULL UNIQUE,
    Nombres VARCHAR(100) NOT NULL,
    Apellidos VARCHAR(100) NOT NULL,
    Telefono VARCHAR(15) NOT NULL,
    Correo VARCHAR(100),
    Direccion VARCHAR(200),
    Estado VARCHAR(15) NOT NULL DEFAULT 'ACTIVO'
);

-- Tabla de vehiculos

CREATE TABLE Vehiculos (
    IdVehiculo INT AUTO_INCREMENT PRIMARY KEY,
    Placa VARCHAR(10) NOT NULL UNIQUE,
    Marca VARCHAR(50) NOT NULL,
    Modelo VARCHAR(50) NOT NULL,
    Anio INT NOT NULL,
    Color VARCHAR(30),
    PrecioPorDia DECIMAL(10,2) NOT NULL,
    Estado VARCHAR(20) NOT NULL DEFAULT 'DISPONIBLE',

    CONSTRAINT CK_Vehiculo_Precio
        CHECK (PrecioPorDia > 0),

    CONSTRAINT CK_Vehiculo_Anio
        CHECK (Anio >= 1900)
);

-- Tabla de contratos

CREATE TABLE Contratos (
    IdContrato INT AUTO_INCREMENT PRIMARY KEY,
    IdCliente INT NOT NULL,
    IdVehiculo INT NOT NULL,
    FechaInicio DATE NOT NULL,
    FechaFin DATE NOT NULL,
    FechaRegistro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PrecioPorDia DECIMAL(10,2) NOT NULL,
    Total DECIMAL(10,2) NOT NULL,
    Estado VARCHAR(20) NOT NULL DEFAULT 'PENDIENTE',

    CONSTRAINT FK_Contrato_Cliente
        FOREIGN KEY (IdCliente)
        REFERENCES Clientes(IdCliente),

    CONSTRAINT FK_Contrato_Vehiculo
        FOREIGN KEY (IdVehiculo)
        REFERENCES Vehiculos(IdVehiculo),

    CONSTRAINT CK_Contrato_Fechas
        CHECK (FechaFin >= FechaInicio),

    CONSTRAINT CK_Contrato_Total
        CHECK (Total > 0)
);

-- Tabla de pagos

CREATE TABLE Pagos (
    IdPago INT AUTO_INCREMENT PRIMARY KEY,
    IdContrato INT NOT NULL,
    FechaPago DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Monto DECIMAL(10,2) NOT NULL,
    MetodoPago VARCHAR(30) NOT NULL,
    Referencia VARCHAR(100),
    Estado VARCHAR(15) NOT NULL DEFAULT 'PAGADO',

    CONSTRAINT FK_Pago_Contrato
        FOREIGN KEY (IdContrato)
        REFERENCES Contratos(IdContrato),

    CONSTRAINT CK_Pago_Monto
        CHECK (Monto > 0)
);