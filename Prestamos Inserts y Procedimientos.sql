USE Proyecto_PrograAvanzadaWeb;
GO


-- TABLA: Material_Prestamo  
CREATE TABLE Material_Prestamo (
    Material_Prestamo_ID INT      PRIMARY KEY IDENTITY(1,1),
    FechaSolicitud       DATETIME NOT NULL DEFAULT GETDATE(),
    FechaAprobacion      DATETIME NULL,
    FechaVencimiento     DATETIME NULL,
    FechaDevolucion      DATETIME NULL,
    Usuario_ID           INT      NOT NULL,
    Material_Catalogo_ID INT      NOT NULL,
    Estado_ID            INT      NOT NULL,
    CONSTRAINT FK_Prestamo_Usuario
        FOREIGN KEY (Usuario_ID)           REFERENCES Usuario(Usuario_ID),
    CONSTRAINT FK_Prestamo_Material
        FOREIGN KEY (Material_Catalogo_ID) REFERENCES Material_Libro(Material_Catalogo_ID),
    CONSTRAINT FK_Prestamo_Estado
        FOREIGN KEY (Estado_ID)            REFERENCES Estado(Estado_ID)
);
GO

-- Estados necesarios para préstamos (insertar si no existen)
INSERT INTO Estado (Estado)
SELECT 'Pendiente_Prestamo'
WHERE NOT EXISTS (SELECT 1 FROM Estado WHERE Estado = 'Pendiente_Prestamo');

INSERT INTO Estado (Estado)
SELECT 'Aprobado'
WHERE NOT EXISTS (SELECT 1 FROM Estado WHERE Estado = 'Aprobado');

INSERT INTO Estado (Estado)
SELECT 'Vencido'
WHERE NOT EXISTS (SELECT 1 FROM Estado WHERE Estado = 'Vencido');

INSERT INTO Estado (Estado)
SELECT 'Devuelto'
WHERE NOT EXISTS (SELECT 1 FROM Estado WHERE Estado = 'Devuelto');
GO



-- SP: sp_SolicitarPrestamo  (RF-09)

IF OBJECT_ID('[dbo].[sp_SolicitarPrestamo]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_SolicitarPrestamo];
GO
CREATE PROCEDURE [dbo].[sp_SolicitarPrestamo]
    @Usuario_ID           INT,
    @Material_Catalogo_ID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- ── RF-09: Verificar que el material exista y esté disponible
    DECLARE @CantidadDisponible INT,
            @EstadoMaterial     VARCHAR(50);

    SELECT  @CantidadDisponible = ML.CantidadDisponible,
            @EstadoMaterial     = E.Estado
    FROM    Material_Libro ML
            INNER JOIN Estado E ON ML.Estado_ID = E.Estado_ID
    WHERE   ML.Material_Catalogo_ID = @Material_Catalogo_ID;

    IF @CantidadDisponible IS NULL
    BEGIN
        RAISERROR('El material especificado no existe.', 16, 1);
        RETURN;
    END

    IF @EstadoMaterial <> 'Disponible'
    BEGIN
        RAISERROR('El material no está disponible para préstamo.', 16, 1);
        RETURN;
    END

    IF @CantidadDisponible <= 0
    BEGIN
        RAISERROR('No hay unidades disponibles para este material.', 16, 1);
        RETURN;
    END

    -- ── RF-09: Verificar que el socio no tenga préstamos vencidos
    IF EXISTS (
        SELECT 1
        FROM   Material_Prestamo MP
               INNER JOIN Estado E ON MP.Estado_ID = E.Estado_ID
        WHERE  MP.Usuario_ID = @Usuario_ID
          AND  E.Estado      = 'Vencido'
    )
    BEGIN
        RAISERROR('El socio tiene préstamos vencidos. Debe regularizar su situación antes de solicitar un nuevo préstamo.', 16, 1);
        RETURN;
    END

    -- ── Verificar que no tenga ya una solicitud activa del mismo material
    IF EXISTS (
        SELECT 1
        FROM   Material_Prestamo MP
               INNER JOIN Estado E ON MP.Estado_ID = E.Estado_ID
        WHERE  MP.Usuario_ID           = @Usuario_ID
          AND  MP.Material_Catalogo_ID = @Material_Catalogo_ID
          AND  E.Estado                IN ('Pendiente_Prestamo', 'Aprobado')
    )
    BEGIN
        RAISERROR('Ya tenés una solicitud activa para este material.', 16, 1);
        RETURN;
    END

    -- ── Crear la solicitud en estado Pendiente
    DECLARE @EstadoPendiente_ID INT;
    SELECT  @EstadoPendiente_ID = Estado_ID FROM Estado WHERE Estado = 'Pendiente_Prestamo';

    INSERT INTO Material_Prestamo
        (FechaSolicitud, FechaAprobacion, FechaVencimiento, FechaDevolucion,
         Usuario_ID, Material_Catalogo_ID, Estado_ID)
    VALUES
        (GETDATE(), NULL, NULL, NULL,
         @Usuario_ID, @Material_Catalogo_ID, @EstadoPendiente_ID);

    DECLARE @NuevoID INT = SCOPE_IDENTITY();

    -- Retornar el registro creado
    SELECT
        MP.Material_Prestamo_ID,
        MP.FechaSolicitud,
        MP.FechaAprobacion,
        MP.FechaVencimiento,
        MP.FechaDevolucion,
        U.Usuario_ID,
        U.Nombre + ' ' + U.Apellidos AS NombreUsuario,
        U.Email,
        ML.Material_Catalogo_ID,
        ML.Titulo  AS TituloMaterial,
        ML.Codigo  AS CodigoMaterial,
        A.Nombre   AS NombreAutor,
        E.Estado_ID,
        E.Estado   AS NombreEstado
    FROM  Material_Prestamo MP
          INNER JOIN Usuario        U  ON MP.Usuario_ID          = U.Usuario_ID
          INNER JOIN Material_Libro ML ON MP.Material_Catalogo_ID = ML.Material_Catalogo_ID
          INNER JOIN Autor          A  ON ML.Autor_ID             = A.Autor_ID
          INNER JOIN Estado         E  ON MP.Estado_ID            = E.Estado_ID
    WHERE MP.Material_Prestamo_ID = @NuevoID;
END
GO



-- SP: sp_AprobarPrestamo  

IF OBJECT_ID('[dbo].[sp_AprobarPrestamo]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_AprobarPrestamo];
GO
CREATE PROCEDURE [dbo].[sp_AprobarPrestamo]
    @Material_Prestamo_ID INT,
    @DiasLimite           INT = 14
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- Validar que la solicitud exista y esté pendiente
    DECLARE @EstadoActual VARCHAR(50),
            @MaterialID   INT;

    SELECT  @EstadoActual = E.Estado,
            @MaterialID   = MP.Material_Catalogo_ID
    FROM    Material_Prestamo MP
            INNER JOIN Estado E ON MP.Estado_ID = E.Estado_ID
    WHERE   MP.Material_Prestamo_ID = @Material_Prestamo_ID;

    IF @EstadoActual IS NULL
    BEGIN
        RAISERROR('La solicitud de préstamo no existe.', 16, 1);
        RETURN;
    END

    IF @EstadoActual <> 'Pendiente_Prestamo'
    BEGIN
        RAISERROR('Solo se pueden aprobar solicitudes en estado Pendiente.', 16, 1);
        RETURN;
    END

    -- Verificar que aún haya unidades disponibles
    DECLARE @Disponibles INT;
    SELECT  @Disponibles = CantidadDisponible
    FROM    Material_Libro
    WHERE   Material_Catalogo_ID = @MaterialID;

    IF @Disponibles <= 0
    BEGIN
        RAISERROR('No quedan unidades disponibles del material.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;

    DECLARE @EstadoAprobado_ID INT;
    SELECT  @EstadoAprobado_ID = Estado_ID FROM Estado WHERE Estado = 'Aprobado';

    -- Registrar FechaAprobacion y FechaVencimiento
    UPDATE Material_Prestamo
    SET    FechaAprobacion  = GETDATE(),
           FechaVencimiento = DATEADD(DAY, @DiasLimite, GETDATE()),
           Estado_ID        = @EstadoAprobado_ID
    WHERE  Material_Prestamo_ID = @Material_Prestamo_ID;

    -- Reducir la cantidad disponible del material
    UPDATE Material_Libro
    SET    CantidadDisponible   = CantidadDisponible - 1,
           FechaActualizacion   = GETDATE()
    WHERE  Material_Catalogo_ID = @MaterialID;

    -- Si quedó sin unidades, cambiar estado del libro a 'Prestado'
    UPDATE Material_Libro
    SET    Estado_ID          = (SELECT Estado_ID FROM Estado WHERE Estado = 'Prestado'),
           FechaActualizacion = GETDATE()
    WHERE  Material_Catalogo_ID = @MaterialID
      AND  CantidadDisponible   = 0;

    COMMIT TRANSACTION;

    SELECT @@ROWCOUNT AS FilasAfectadas;
END
GO



-- SP: sp_ObtenerPrestamosPorUsuario

IF OBJECT_ID('[dbo].[sp_ObtenerPrestamosPorUsuario]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ObtenerPrestamosPorUsuario];
GO
CREATE PROCEDURE [dbo].[sp_ObtenerPrestamosPorUsuario]
    @Usuario_ID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        MP.Material_Prestamo_ID,
        MP.FechaSolicitud,
        MP.FechaAprobacion,
        MP.FechaVencimiento,
        MP.FechaDevolucion,
        ML.Material_Catalogo_ID,
        ML.Titulo  AS TituloMaterial,
        ML.Codigo  AS CodigoMaterial,
        A.Nombre   AS NombreAutor,
        E.Estado_ID,
        E.Estado   AS NombreEstado
    FROM  Material_Prestamo MP
          INNER JOIN Material_Libro ML ON MP.Material_Catalogo_ID = ML.Material_Catalogo_ID
          INNER JOIN Autor           A ON ML.Autor_ID              = A.Autor_ID
          INNER JOIN Estado          E ON MP.Estado_ID             = E.Estado_ID
    WHERE MP.Usuario_ID = @Usuario_ID
    ORDER BY MP.FechaSolicitud DESC;
END
GO



-- SP: sp_ObtenerTodosPrestamos  (administrador)

IF OBJECT_ID('[dbo].[sp_ObtenerTodosPrestamos]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ObtenerTodosPrestamos];
GO
CREATE PROCEDURE [dbo].[sp_ObtenerTodosPrestamos]
    @Estado_ID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        MP.Material_Prestamo_ID,
        MP.FechaSolicitud,
        MP.FechaAprobacion,
        MP.FechaVencimiento,
        MP.FechaDevolucion,
        U.Usuario_ID,
        U.Nombre + ' ' + U.Apellidos AS NombreUsuario,
        U.Email,
        ML.Material_Catalogo_ID,
        ML.Titulo  AS TituloMaterial,
        ML.Codigo  AS CodigoMaterial,
        A.Nombre   AS NombreAutor,
        E.Estado_ID,
        E.Estado   AS NombreEstado
    FROM  Material_Prestamo MP
          INNER JOIN Usuario        U  ON MP.Usuario_ID          = U.Usuario_ID
          INNER JOIN Material_Libro ML ON MP.Material_Catalogo_ID = ML.Material_Catalogo_ID
          INNER JOIN Autor          A  ON ML.Autor_ID             = A.Autor_ID
          INNER JOIN Estado         E  ON MP.Estado_ID            = E.Estado_ID
    WHERE (@Estado_ID IS NULL OR MP.Estado_ID = @Estado_ID)
    ORDER BY MP.FechaSolicitud DESC;
END
GO


-- ============================================================
-- SP: sp_ObtenerEstadosPrestamo
-- ============================================================
IF OBJECT_ID('[dbo].[sp_ObtenerEstadosPrestamo]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ObtenerEstadosPrestamo];
GO
CREATE PROCEDURE [dbo].[sp_ObtenerEstadosPrestamo]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Estado_ID, Estado
    FROM   Estado
    WHERE  Estado IN ('Pendiente_Prestamo', 'Aprobado', 'Vencido', 'Devuelto')
    ORDER BY Estado ASC;
END
GO


--- PONER EL ID ESTADO QUE SEA DISPONIBLE !!!

SELECT * FROM Estado;
--UPDATE Material_Libro
--SET Estado_ID = 11
--WHERE Estado_ID = 6;