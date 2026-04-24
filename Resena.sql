USE Proyecto_PrograAvanzadaWeb;
GO
 DROP TABLE IF EXISTS [Reseña];
-- TABLA
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Reseña')
BEGIN
    CREATE TABLE [Reseña] (
        Resena_ID INT PRIMARY KEY IDENTITY(1,1),
        Calificacion INT NOT NULL,
        Comentario VARCHAR(1000) NOT NULL,
        FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
        Usuario_ID INT NOT NULL,
        Material_Catalogo_ID INT NOT NULL,
        Estado_ID INT NOT NULL DEFAULT 3,
 
        CONSTRAINT FK_Resena_Usuario
            FOREIGN KEY (Usuario_ID) REFERENCES Usuario(Usuario_ID),
 
        CONSTRAINT FK_Resena_Material
            FOREIGN KEY (Material_Catalogo_ID) REFERENCES Material_Libro(Material_Catalogo_ID),
 
        CONSTRAINT FK_Resena_Estado
            FOREIGN KEY (Estado_ID) REFERENCES Estado(Estado_ID),
 
        -- Calificación debe ser entre 1 y 5
        CONSTRAINT CK_Resena_Calificacion
            CHECK (Calificacion BETWEEN 1 AND 5)
    );
    PRINT 'Tabla Reseña creada correctamente.';
END
ELSE
    PRINT 'La tabla Reseña ya existe, se omite la creación.';
GO
 

-- SP: sp_RegistrarResena
-- RF-14: Socio registra una reseña sobre un material.
IF OBJECT_ID('[dbo].[sp_RegistrarResena]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_RegistrarResena];
GO
CREATE PROCEDURE [dbo].[sp_RegistrarResena]
    @Calificacion         INT,
    @Comentario           VARCHAR(1000),
    @Usuario_ID           INT,
    @Material_Catalogo_ID INT
AS
BEGIN
    SET NOCOUNT ON;
 
    -- Validación: calificación entre 1 y 5
    IF @Calificacion < 1 OR @Calificacion > 5
    BEGIN
        RAISERROR('La calificación debe estar entre 1 y 5.', 16, 1);
        RETURN;
    END
 
    -- Validación: el usuario no puede tener ya una reseña
    IF EXISTS (
        SELECT 1 FROM [Reseña]
        WHERE Usuario_ID = @Usuario_ID
          AND Material_Catalogo_ID = @Material_Catalogo_ID
          AND Estado_ID IN (1, 3)
    )
    BEGIN
        RAISERROR('Ya tenés una reseña registrada para este material.', 16, 1);
        RETURN;
    END
 
    -- Inserta la reseña en estado Pendiente (3)
    INSERT INTO [Reseña] (
        Calificacion,
        Comentario,
        FechaCreacion,
        Usuario_ID,
        Material_Catalogo_ID,
        Estado_ID
    )
    VALUES (
        @Calificacion,
        @Comentario,
        GETDATE(),
        @Usuario_ID,
        @Material_Catalogo_ID,
        3  -- Pendiente
    );
 
    -- Retorna el ID de la reseña creada
    SELECT SCOPE_IDENTITY() AS Resena_ID;
END
GO
 

-- SP: sp_ObtenerResenasPorMaterial
IF OBJECT_ID('[dbo].[sp_ObtenerResenasPorMaterial]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ObtenerResenasPorMaterial];
GO
CREATE PROCEDURE [dbo].[sp_ObtenerResenasPorMaterial]
    @Material_Catalogo_ID INT,
    @SoloAprobadas        BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
 
    SELECT
        R.Resena_ID AS Resena_ID,
        R.Calificacion AS Calificacion,
        R.Comentario,
        R.FechaCreacion AS FechaCreacion,
        R.Usuario_ID,
        U.Nombre + ' ' + U.Apellidos AS NombreUsuario,
        R.Material_Catalogo_ID,
        R.Estado_ID,
        E.Estado AS NombreEstado
    FROM [Reseña] R
        INNER JOIN Usuario U ON R.Usuario_ID           = U.Usuario_ID
        INNER JOIN Estado  E ON R.Estado_ID            = E.Estado_ID
    WHERE R.Material_Catalogo_ID = @Material_Catalogo_ID
      AND (
            @SoloAprobadas = 0
            OR R.Estado_ID = 1
          )
    ORDER BY R.FechaCreacion DESC;
END
GO
 
-- SP: sp_ObtenerResenasPendientes
IF OBJECT_ID('[dbo].[sp_ObtenerResenasPendientes]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ObtenerResenasPendientes];
GO
CREATE PROCEDURE [dbo].[sp_ObtenerResenasPendientes]
AS
BEGIN
    SET NOCOUNT ON;
 
    SELECT
        R.Resena_ID AS Resena_ID,
        R.Calificacion AS Calificacion,
        R.Comentario,
        R.FechaCreacion AS FechaCreacion,
        R.Usuario_ID,
        U.Nombre + ' ' + U.Apellidos AS NombreUsuario,
        R.Material_Catalogo_ID,
        ML.Titulo AS TituloMaterial,
        R.Estado_ID,
        E.Estado AS NombreEstado
    FROM [Reseña] R
        INNER JOIN Usuario U ON R.Usuario_ID = U.Usuario_ID
        INNER JOIN Estado E ON R.Estado_ID  = E.Estado_ID
        INNER JOIN Material_Libro ML ON R.Material_Catalogo_ID = ML.Material_Catalogo_ID
    WHERE R.Estado_ID = 3
    ORDER BY R.FechaCreacion ASC;
END
GO
 
-- SP: sp_ModerarResena
-- RF-15: Admin aprueba o rechaza
IF OBJECT_ID('[dbo].[sp_ModerarResena]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ModerarResena];
GO
CREATE PROCEDURE [dbo].[sp_ModerarResena]
    @Resena_ID INT,
    @Estado_ID INT
AS
BEGIN
    SET NOCOUNT ON;
 
    -- Validación: solo se puede aprobar (1) o rechazar (2)
    IF @Estado_ID NOT IN (1, 2)
    BEGIN
        RAISERROR('Estado no válido. Use 1 (Aprobar) o 2 (Rechazar).', 16, 1);
        RETURN;
    END
 
    -- Validación: la reseña debe existir
    IF NOT EXISTS (SELECT 1 FROM [Reseña] WHERE Resena_ID = @Resena_ID)
    BEGIN
        RAISERROR('La reseña especificada no existe.', 16, 1);
        RETURN;
    END
 
    UPDATE [Reseña]
    SET Estado_ID = @Estado_ID
    WHERE Resena_ID = @Resena_ID;
 
    SELECT @@ROWCOUNT AS FilasAfectadas;
END
GO
 
-- VERIFICACIÓN FINAL
SELECT 'Tabla'  AS Tipo, name AS Nombre FROM sys.tables    WHERE name = 'Reseña'
UNION ALL
SELECT 'SP',              name          FROM sys.procedures WHERE name IN (
    'sp_RegistrarResena',
    'sp_ObtenerResenasPorMaterial',
    'sp_ObtenerResenasPendientes',
    'sp_ModerarResena'
)
ORDER BY Tipo, Nombre;