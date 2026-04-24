CREATE DATABASE Proyecto_PrograAvanzadaWeb;

USE Proyecto_PrograAvanzadaWeb;
---Creación de Tablas---

-- TABLA ESTADO

CREATE TABLE Estado (
    Estado_ID INT PRIMARY KEY IDENTITY(1,1),
    Estado VARCHAR(50) NOT NULL
);


-- TABLA ROL

CREATE TABLE Rol (
    Rol_ID INT PRIMARY KEY IDENTITY(1,1),
    Rol VARCHAR(50) NOT NULL,
    Estado_ID INT NOT NULL,
    CONSTRAINT FK_Rol_Estado
        FOREIGN KEY (Estado_ID) REFERENCES Estado(Estado_ID)
);
GO

-- TABLA USUARIO

CREATE TABLE Usuario (
    Usuario_ID INT PRIMARY KEY IDENTITY(1,1),
    Nombre VARCHAR(100) NOT NULL,
    Apellidos VARCHAR(150) NOT NULL,
    Email VARCHAR(150) NOT NULL UNIQUE,
    Contrasenna VARCHAR(255) NOT NULL,
    FechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),
    Rol_ID INT NOT NULL,
    Estado_ID INT NOT NULL,
    CONSTRAINT FK_Usuario_Rol
        FOREIGN KEY (Rol_ID) REFERENCES Rol(Rol_ID),
    CONSTRAINT FK_Usuario_Estado
        FOREIGN KEY (Estado_ID) REFERENCES Estado(Estado_ID)
);
GO


-- TABLA RECUPERACION CONTRASEÑA

CREATE TABLE Recuperacion_Contrasenna (
    Recuperacion_ID INT PRIMARY KEY IDENTITY(1,1),
    Token VARCHAR(255) NOT NULL,
    CaducaEn DATETIME NOT NULL,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
    Usuario_ID INT NOT NULL,
    Estado_ID INT NOT NULL,
    CONSTRAINT FK_Recuperacion_Usuario
        FOREIGN KEY (Usuario_ID) REFERENCES Usuario(Usuario_ID),
    CONSTRAINT FK_Recuperacion_Estado
        FOREIGN KEY (Estado_ID) REFERENCES Estado(Estado_ID)
);
GO

                                                    ---Inserts---

-- ESTADOS
INSERT INTO Estado (Estado)
VALUES ('Activo'),
       ('Inactivo'),
       ('Pendiente'),
       ('Usado'),
       ('Expirado');
GO

-- ROLES
INSERT INTO Rol (Rol, Estado_ID)
VALUES ('Administrador', 1),
       ('Usuario', 1);
GO
-- USUARIOS
INSERT INTO Usuario (Nombre, Apellidos, Email, Contrasenna, Rol_ID, Estado_ID)
VALUES ('Juan', 'Gomez Solano', 'juan@email.com', '123456', 2, 1);
GO

											---Procedimientos Almacenados---
CREATE OR ALTER PROCEDURE [dbo.sp_RegistrarCuenta]
    @Nombre             VARCHAR(100),
    @Apellidos          VARCHAR(150),
    @CorreoElectronico  VARCHAR(150),
    @Contrasenna        VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RolID INT,
            @EstadoID INT;

    SELECT @RolID = Rol_ID
    FROM Rol
    WHERE Rol = 'Usuario';

    SELECT @EstadoID = Estado_ID
    FROM Estado
    WHERE Estado = 'Activo';

    IF @RolID IS NULL OR @EstadoID IS NULL
    BEGIN
        RAISERROR('No existe el rol Usuario o el estado Activo.', 16, 1);
        RETURN;
    END

    IF EXISTS (
        SELECT 1
        FROM Usuario
        WHERE Email = @CorreoElectronico
    )
    BEGIN
        RAISERROR('Ya existe un usuario registrado con ese correo.', 16, 1);
        RETURN;
    END

    INSERT INTO Usuario (
        Nombre,
        Apellidos,
        Email,
        Contrasenna,
        FechaRegistro,
        Rol_ID,
        Estado_ID
    )
    VALUES (
        @Nombre,
        @Apellidos,
        @CorreoElectronico,
        @Contrasenna,
        GETDATE(),
        @RolID,
        @EstadoID
    );

    SELECT SCOPE_IDENTITY() AS Usuario_ID;
END
GO

CREATE OR ALTER PROCEDURE [dbo.sp_IniciarSesion]
    @CorreoElectronico VARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        U.Usuario_ID,
        U.Nombre,
        U.Apellidos,
        U.Email,
        U.Contrasenna,
        U.FechaRegistro,
        U.Rol_ID,
        R.Rol AS NombreRol,
        U.Estado_ID,
        E.Estado AS NombreEstado
    FROM Usuario U
    INNER JOIN Rol R ON U.Rol_ID = R.Rol_ID
    INNER JOIN Estado E ON U.Estado_ID = E.Estado_ID
    WHERE U.Email = @CorreoElectronico
      AND E.Estado = 'Activo';
END
GO

CREATE OR ALTER PROCEDURE [dbo.sp_ValidarCorreo]
    @CorreoElectronico VARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        U.Usuario_ID,
        U.Nombre,
        U.Apellidos,
        U.Email,
        U.Estado_ID,
        E.Estado AS NombreEstado
    FROM Usuario U
    INNER JOIN Estado E ON U.Estado_ID = E.Estado_ID
    WHERE U.Email = @CorreoElectronico
      AND E.Estado = 'Activo';
END
GO

CREATE OR ALTER PROCEDURE [dbo.sp_ActualizarContrasenna]
    @Usuario_ID INT,
    @Contrasenna VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Usuario
    SET Contrasenna = @Contrasenna
    WHERE Usuario_ID = @Usuario_ID;
END
GO

CREATE OR ALTER PROCEDURE [dbo.sp_CrearRecuperacionContrasenna]
    @Token VARCHAR(255),
    @CaducaEn DATETIME,
    @Usuario_ID INT,
    @Estado_ID INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Recuperacion_Contrasenna (
        Token,
        CaducaEn,
        FechaCreacion,
        Usuario_ID,
        Estado_ID
    )
    VALUES (
        @Token,
        @CaducaEn,
        GETDATE(),
        @Usuario_ID,
        @Estado_ID
    );
END
GO
CREATE OR ALTER PROCEDURE [dbo.sp_ObtenerRecuperacionPorToken]
    @Token VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1
        Recuperacion_ID,
        Token,
        CaducaEn,
        FechaCreacion,
        Usuario_ID,
        Estado_ID
    FROM Recuperacion_Contrasenna
    WHERE Token = @Token;
END
GO
CREATE OR ALTER PROCEDURE [dbo.sp_ActualizarEstadoRecuperacion]
    @Token VARCHAR(255),
    @Estado_ID INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Recuperacion_Contrasenna
    SET Estado_ID = @Estado_ID
    WHERE Token = @Token;
END
GO