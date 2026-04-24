-- ============================================================
-- ARCHIVO : Imagenes_BD.sql
-- PROPÓSITO: Tabla y SPs para manejo de imágenes de materiales
-- ============================================================

USE Proyecto_PrograAvanzadaWeb;
GO

-- ------------------------------------------------------------
-- TABLA: Material_Imagen
-- Propósito: Almacena las rutas de las imágenes de cada material.
--            La imagen física se guarda en wwwroot/uploads/materiales/
--            pero aquí solo se guarda la ruta relativa.
--            Un material puede tener múltiples imágenes.
-- ------------------------------------------------------------
CREATE TABLE Material_Imagen (
    -- PK autoincremental
    Imagen_ID             INT           PRIMARY KEY IDENTITY(1,1),

    -- Ruta relativa de la imagen dentro de wwwroot
    -- Ej: /uploads/materiales/LIB-0001_abc123.jpg
    RutaImagen            VARCHAR(500)  NOT NULL,

    -- Nombre original del archivo subido (para referencia)
    NombreOriginal        VARCHAR(255)  NOT NULL,

    -- Fecha en que se subió la imagen
    FechaSubida           DATETIME      NOT NULL DEFAULT GETDATE(),

    -- FK: a qué material pertenece esta imagen
    Material_Catalogo_ID  INT           NOT NULL,

    -- FK: estado de la imagen (Activo/Inactivo para eliminación lógica)
    Estado_ID             INT           NOT NULL DEFAULT 1,

    CONSTRAINT FK_Imagen_Material
        FOREIGN KEY (Material_Catalogo_ID)
        REFERENCES Material_Libro(Material_Catalogo_ID),

    CONSTRAINT FK_Imagen_Estado
        FOREIGN KEY (Estado_ID)
        REFERENCES Estado(Estado_ID)
);
GO


-- ------------------------------------------------------------
-- SP: sp_RegistrarImagen
-- Propósito: Registra una nueva imagen para un material.
--            Se llama una vez por cada imagen subida.
-- ------------------------------------------------------------
IF OBJECT_ID('[dbo].[sp_RegistrarImagen]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_RegistrarImagen];
GO
CREATE PROCEDURE [dbo].[sp_RegistrarImagen]
    @RutaImagen           VARCHAR(500),
    @NombreOriginal       VARCHAR(255),
    @Material_Catalogo_ID INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Valida que el material exista antes de registrar la imagen
    IF NOT EXISTS (
        SELECT 1 FROM Material_Libro
        WHERE Material_Catalogo_ID = @Material_Catalogo_ID
    )
    BEGIN
        RAISERROR('El material especificado no existe.', 16, 1);
        RETURN;
    END

    -- Inserta la imagen con estado Activo (1)
    INSERT INTO Material_Imagen (RutaImagen, NombreOriginal, FechaSubida, Material_Catalogo_ID, Estado_ID)
    VALUES (@RutaImagen, @NombreOriginal, GETDATE(), @Material_Catalogo_ID, 1);

    -- Retorna el ID de la imagen recién creada
    SELECT SCOPE_IDENTITY() AS Imagen_ID;
END
GO


-- ------------------------------------------------------------
-- SP: sp_ObtenerImagenesPorMaterial
-- Propósito: Retorna todas las imágenes activas de un material.
--            Se usa para mostrar la galería en la tarjeta y modal.
-- ------------------------------------------------------------
IF OBJECT_ID('[dbo].[sp_ObtenerImagenesPorMaterial]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ObtenerImagenesPorMaterial];
GO
CREATE PROCEDURE [dbo].[sp_ObtenerImagenesPorMaterial]
    @Material_Catalogo_ID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        MI.Imagen_ID,
        MI.RutaImagen,
        MI.NombreOriginal,
        MI.FechaSubida,
        MI.Material_Catalogo_ID
    FROM Material_Imagen MI
        INNER JOIN Estado E ON MI.Estado_ID = E.Estado_ID
    WHERE MI.Material_Catalogo_ID = @Material_Catalogo_ID
      AND E.Estado = 'Activo'   -- Solo imágenes activas
    ORDER BY MI.FechaSubida ASC; -- Las más antiguas primero
END
GO


-- ------------------------------------------------------------
-- SP: sp_EliminarImagen
-- Propósito: Eliminación lógica de una imagen (Estado ? Inactivo).
--            NO borra el archivo físico (eso lo hace la API).
--            Retorna la ruta para que la API pueda borrar el archivo.
-- ------------------------------------------------------------
IF OBJECT_ID('[dbo].[sp_EliminarImagen]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_EliminarImagen];
GO
CREATE PROCEDURE [dbo].[sp_EliminarImagen]
    @Imagen_ID INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Primero recupera la ruta para que la API elimine el archivo físico
    DECLARE @Ruta VARCHAR(500);
    SELECT @Ruta = RutaImagen
    FROM Material_Imagen
    WHERE Imagen_ID = @Imagen_ID;

    IF @Ruta IS NULL
    BEGIN
        RAISERROR('La imagen especificada no existe.', 16, 1);
        RETURN;
    END

    -- Eliminación lógica: cambia a Inactivo
    UPDATE Material_Imagen
    SET Estado_ID = 2  -- Inactivo
    WHERE Imagen_ID = @Imagen_ID;

    -- Retorna la ruta para que la API elimine el archivo físico
    SELECT @Ruta AS RutaImagen;
END
GO


-- ------------------------------------------------------------
-- SP: sp_ObtenerImagenPorID
-- Propósito: Retorna los datos de una imagen específica.
--            Usado al eliminar para obtener la ruta del archivo.
-- ------------------------------------------------------------
IF OBJECT_ID('[dbo].[sp_ObtenerImagenPorID]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ObtenerImagenPorID];
GO
CREATE PROCEDURE [dbo].[sp_ObtenerImagenPorID]
    @Imagen_ID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Imagen_ID,
        RutaImagen,
        NombreOriginal,
        FechaSubida,
        Material_Catalogo_ID,
        Estado_ID
    FROM Material_Imagen
    WHERE Imagen_ID = @Imagen_ID;
END
GO
