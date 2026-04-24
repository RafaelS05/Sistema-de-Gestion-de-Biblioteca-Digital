USE Proyecto_PrograAvanzadaWeb;
GO

-- ============================================================
-- NUEVOS ESTADOS PARA EL MÓDULO DE RESERVAS
-- ============================================================
INSERT INTO Estado (Estado)
VALUES ('Notificada'),
       ('Cancelada');
GO
-- Nota: 'Pendiente' ya existe en la tabla Estado (ID = 3).
-- Verificá los IDs resultantes con: SELECT * FROM Estado;


-- ============================================================
-- TABLA RESERVA
-- ============================================================
CREATE TABLE Reserva (
    Reserva_ID           INT      PRIMARY KEY IDENTITY(1,1),
    Material_Catalogo_ID INT      NOT NULL,
    Usuario_ID           INT      NOT NULL,
    FechaReserva         DATETIME NOT NULL DEFAULT GETDATE(),
    Estado_ID            INT      NOT NULL,
    CONSTRAINT FK_Reserva_Material
        FOREIGN KEY (Material_Catalogo_ID) REFERENCES Material_Libro(Material_Catalogo_ID),
    CONSTRAINT FK_Reserva_Usuario
        FOREIGN KEY (Usuario_ID) REFERENCES Usuario(Usuario_ID),
    CONSTRAINT FK_Reserva_Estado
        FOREIGN KEY (Estado_ID) REFERENCES Estado(Estado_ID)
);
GO


-- ============================================================
-- SP: Registrar Reserva (RF-12)
-- ============================================================
IF OBJECT_ID('[dbo].[sp_RegistrarReserva]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_RegistrarReserva];
GO
CREATE PROCEDURE [dbo].[sp_RegistrarReserva]
    @Material_Catalogo_ID INT,
    @Usuario_ID           INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Verificar que el material exista
    IF NOT EXISTS (SELECT 1 FROM Material_Libro WHERE Material_Catalogo_ID = @Material_Catalogo_ID)
    BEGIN
        RAISERROR('El material especificado no existe.', 16, 1);
        RETURN;
    END

    -- Buscar el ID del estado Pendiente dinámicamente
    DECLARE @EstadoPendienteID INT;
    SELECT @EstadoPendienteID = Estado_ID FROM Estado WHERE Estado = 'Pendiente';

    -- Verificar que el socio no tenga ya una reserva pendiente para este material
    IF EXISTS (
        SELECT 1 FROM Reserva
        WHERE Material_Catalogo_ID = @Material_Catalogo_ID
          AND Usuario_ID           = @Usuario_ID
          AND Estado_ID            = @EstadoPendienteID
    )
    BEGIN
        RAISERROR('Ya tenés una reserva pendiente para este material.', 16, 1);
        RETURN;
    END

    INSERT INTO Reserva (Material_Catalogo_ID, Usuario_ID, FechaReserva, Estado_ID)
    VALUES (@Material_Catalogo_ID, @Usuario_ID, GETDATE(), @EstadoPendienteID);

    SELECT SCOPE_IDENTITY() AS Reserva_ID;
END
GO


-- ============================================================
-- SP: Obtener Reservas por Usuario (para el socio)
-- ============================================================
IF OBJECT_ID('[dbo].[sp_ObtenerReservasPorUsuario]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ObtenerReservasPorUsuario];
GO
CREATE PROCEDURE [dbo].[sp_ObtenerReservasPorUsuario]
    @Usuario_ID INT,
    @Estado_ID  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        R.Reserva_ID,
        R.Material_Catalogo_ID,
        ML.Titulo,
        ML.Codigo,
        A.Nombre            AS NombreAutor,
        R.Usuario_ID,
        U.Nombre + ' ' + U.Apellidos AS NombreUsuario,
        U.Email             AS EmailUsuario,
        R.FechaReserva,
        R.Estado_ID,
        E.Estado            AS NombreEstado
    FROM Reserva R
        INNER JOIN Material_Libro ML ON R.Material_Catalogo_ID = ML.Material_Catalogo_ID
        INNER JOIN Autor          A  ON ML.Autor_ID             = A.Autor_ID
        INNER JOIN Usuario        U  ON R.Usuario_ID             = U.Usuario_ID
        INNER JOIN Estado         E  ON R.Estado_ID              = E.Estado_ID
    WHERE R.Usuario_ID = @Usuario_ID
      AND (@Estado_ID IS NULL OR R.Estado_ID = @Estado_ID)
    ORDER BY R.FechaReserva DESC;
END
GO


-- ============================================================
-- SP: Obtener Todas las Reservas (para el administrador)
-- ============================================================
IF OBJECT_ID('[dbo].[sp_ObtenerTodasReservas]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ObtenerTodasReservas];
GO
CREATE PROCEDURE [dbo].[sp_ObtenerTodasReservas]
    @Estado_ID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        R.Reserva_ID,
        R.Material_Catalogo_ID,
        ML.Titulo,
        ML.Codigo,
        A.Nombre            AS NombreAutor,
        R.Usuario_ID,
        U.Nombre + ' ' + U.Apellidos AS NombreUsuario,
        U.Email             AS EmailUsuario,
        R.FechaReserva,
        R.Estado_ID,
        E.Estado            AS NombreEstado
    FROM Reserva R
        INNER JOIN Material_Libro ML ON R.Material_Catalogo_ID = ML.Material_Catalogo_ID
        INNER JOIN Autor          A  ON ML.Autor_ID             = A.Autor_ID
        INNER JOIN Usuario        U  ON R.Usuario_ID             = U.Usuario_ID
        INNER JOIN Estado         E  ON R.Estado_ID              = E.Estado_ID
    WHERE (@Estado_ID IS NULL OR R.Estado_ID = @Estado_ID)
    ORDER BY R.FechaReserva DESC;
END
GO


-- ============================================================
-- SP: Obtener Reserva por ID
-- ============================================================
IF OBJECT_ID('[dbo].[sp_ObtenerReservaPorID]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ObtenerReservaPorID];
GO
CREATE PROCEDURE [dbo].[sp_ObtenerReservaPorID]
    @Reserva_ID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        R.Reserva_ID,
        R.Material_Catalogo_ID,
        ML.Titulo,
        ML.Codigo,
        A.Nombre            AS NombreAutor,
        R.Usuario_ID,
        U.Nombre + ' ' + U.Apellidos AS NombreUsuario,
        U.Email             AS EmailUsuario,
        R.FechaReserva,
        R.Estado_ID,
        E.Estado            AS NombreEstado
    FROM Reserva R
        INNER JOIN Material_Libro ML ON R.Material_Catalogo_ID = ML.Material_Catalogo_ID
        INNER JOIN Autor          A  ON ML.Autor_ID             = A.Autor_ID
        INNER JOIN Usuario        U  ON R.Usuario_ID             = U.Usuario_ID
        INNER JOIN Estado         E  ON R.Estado_ID              = E.Estado_ID
    WHERE R.Reserva_ID = @Reserva_ID;
END
GO


-- ============================================================
-- SP: Cambiar Estado de Reserva
-- ============================================================
IF OBJECT_ID('[dbo].[sp_CambiarEstadoReserva]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_CambiarEstadoReserva];
GO
CREATE PROCEDURE [dbo].[sp_CambiarEstadoReserva]
    @Reserva_ID INT,
    @Estado_ID  INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Reserva WHERE Reserva_ID = @Reserva_ID)
    BEGIN
        RAISERROR('La reserva especificada no existe.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Estado WHERE Estado_ID = @Estado_ID)
    BEGIN
        RAISERROR('El estado especificado no es válido.', 16, 1);
        RETURN;
    END

    UPDATE Reserva
    SET Estado_ID = @Estado_ID
    WHERE Reserva_ID = @Reserva_ID;

    SELECT @@ROWCOUNT AS FilasAfectadas;
END
GO


-- ============================================================
-- SP: Obtener Reservas Pendientes por Material (RF-13 - notificaciones)
-- ============================================================
IF OBJECT_ID('[dbo].[sp_ObtenerReservasPendientesPorMaterial]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ObtenerReservasPendientesPorMaterial];
GO
CREATE PROCEDURE [dbo].[sp_ObtenerReservasPendientesPorMaterial]
    @Material_Catalogo_ID INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @EstadoPendienteID INT;
    SELECT @EstadoPendienteID = Estado_ID FROM Estado WHERE Estado = 'Pendiente';

    SELECT
        R.Reserva_ID,
        R.Material_Catalogo_ID,
        ML.Titulo,
        ML.Codigo,
        A.Nombre            AS NombreAutor,
        R.Usuario_ID,
        U.Nombre + ' ' + U.Apellidos AS NombreUsuario,
        U.Email             AS EmailUsuario,
        R.FechaReserva,
        R.Estado_ID,
        E.Estado            AS NombreEstado
    FROM Reserva R
        INNER JOIN Material_Libro ML ON R.Material_Catalogo_ID = ML.Material_Catalogo_ID
        INNER JOIN Autor          A  ON ML.Autor_ID             = A.Autor_ID
        INNER JOIN Usuario        U  ON R.Usuario_ID             = U.Usuario_ID
        INNER JOIN Estado         E  ON R.Estado_ID              = E.Estado_ID
    WHERE R.Material_Catalogo_ID = @Material_Catalogo_ID
      AND R.Estado_ID = @EstadoPendienteID
    ORDER BY R.FechaReserva ASC;  -- El primero en reservar, el primero en ser notificado
END
GO


-- ============================================================
-- SP: Obtener Estados de Reserva (para dropdowns)
-- ============================================================
IF OBJECT_ID('[dbo].[sp_ObtenerEstadosReserva]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ObtenerEstadosReserva];
GO
CREATE PROCEDURE [dbo].[sp_ObtenerEstadosReserva]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Estado_ID, Estado
    FROM Estado
    WHERE Estado IN ('Pendiente', 'Notificada', 'Cancelada')
    ORDER BY Estado ASC;
END
GO


-- ============================================================
-- VERIFICACIÓN FINAL
-- ============================================================
SELECT 'Tablas' AS Tipo, name AS Nombre FROM sys.tables  WHERE name = 'Reserva'
UNION ALL
SELECT 'SP', name FROM sys.procedures WHERE name LIKE '%Reserva%'
ORDER BY Tipo, Nombre;