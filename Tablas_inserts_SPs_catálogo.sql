USE Proyecto_PrograAvanzadaWeb;
GO


CREATE TABLE Categoria (
    Categoria_ID INT          PRIMARY KEY IDENTITY(1,1),
    Categoria    VARCHAR(100) NOT NULL,
    Estado_ID    INT          NOT NULL,
    CONSTRAINT FK_Categoria_Estado
        FOREIGN KEY (Estado_ID) REFERENCES Estado(Estado_ID)
);
GO

CREATE TABLE Autor (
    Autor_ID  INT          PRIMARY KEY IDENTITY(1,1),
    Nombre    VARCHAR(150) NOT NULL,
    Estado_ID INT          NOT NULL,
    CONSTRAINT FK_Autor_Estado
        FOREIGN KEY (Estado_ID) REFERENCES Estado(Estado_ID)
);
GO

CREATE TABLE Material_Libro (
    Material_Catalogo_ID INT           PRIMARY KEY IDENTITY(1,1),
    Codigo               VARCHAR(20)   NOT NULL UNIQUE,
    Titulo               VARCHAR(200)  NOT NULL,
    Descripcion          VARCHAR(1000) NOT NULL,
    CantidadTotal        INT           NOT NULL DEFAULT 0,
    CantidadDisponible   INT           NOT NULL DEFAULT 0,
    FechaCreacion        DATETIME      NOT NULL DEFAULT GETDATE(),
    FechaActualizacion   DATETIME      NOT NULL DEFAULT GETDATE(),
    Categoria_ID         INT           NOT NULL,
    Estado_ID            INT           NOT NULL,
    Autor_ID             INT           NOT NULL,
    CONSTRAINT FK_Material_Categoria
        FOREIGN KEY (Categoria_ID) REFERENCES Categoria(Categoria_ID),
    CONSTRAINT FK_Material_Estado
        FOREIGN KEY (Estado_ID) REFERENCES Estado(Estado_ID),
    CONSTRAINT FK_Material_Autor
        FOREIGN KEY (Autor_ID) REFERENCES Autor(Autor_ID)
);
GO

-- Inserts
INSERT INTO Estado (Estado)
VALUES ('Usado'),
       ('Disponible'),
       ('Prestado'),
       ('Dañado'),
       ('Perdido');
GO

-- Categorías
INSERT INTO Categoria (Categoria, Estado_ID)
VALUES ('Literatura',     1),
       ('Ciencia',        1),
       ('Historia',       1),
       ('Tecnología',     1),
       ('Arte y Cultura', 1),
       ('Matemáticas',    1),
       ('Filosofía',      1),
       ('Derecho',        1);
GO

-- Autores
INSERT INTO Autor (Nombre, Estado_ID)
VALUES ('Gabriel García Márquez', 1),
       ('Isaac Asimov',           1),
       ('Yuval Noah Harari',      1),
       ('Robert C. Martin',       1);
GO

-- Materiales de ejemplo
INSERT INTO Material_Libro
    (Codigo, Titulo, Descripcion, CantidadTotal, CantidadDisponible, Categoria_ID, Estado_ID, Autor_ID)
VALUES
    ('LIB-0001', 'Cien Años de Soledad',
     'Novela que narra la historia de la familia Buendía a lo largo de siete generaciones.',
     5, 5, 1, 6, 1),
    ('LIB-0002', 'Yo, Robot',
     'Colección de relatos de ciencia ficción que exploran la relación entre humanos y robots.',
     3, 3, 2, 6, 2),
    ('LIB-0003', 'Sapiens: De animales a dioses',
     'Recorrido por la historia de la humanidad desde la prehistoria hasta la actualidad.',
     4, 4, 3, 6, 3),
    ('LIB-0004', 'Código Limpio',
     'Guía de buenas prácticas para escribir software legible, mantenible y eficiente.',
     2, 2, 4, 6, 4);
GO


-- SPs del Catálogo
IF OBJECT_ID('[dbo].[sp_ObtenerCatalogo]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ObtenerCatalogo];
GO
CREATE PROCEDURE [dbo].[sp_ObtenerCatalogo]
    @Estado_ID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ML.Material_Catalogo_ID,
        ML.Codigo,
        ML.Titulo,
        ML.Descripcion,
        ML.CantidadTotal,
        ML.CantidadDisponible,
        ML.FechaCreacion,
        ML.FechaActualizacion,
        A.Autor_ID,
        A.Nombre    AS NombreAutor,
        C.Categoria_ID,
        C.Categoria AS NombreCategoria,
        E.Estado_ID,
        E.Estado    AS NombreEstado
    FROM Material_Libro ML
        INNER JOIN Autor     A ON ML.Autor_ID     = A.Autor_ID
        INNER JOIN Categoria C ON ML.Categoria_ID = C.Categoria_ID
        INNER JOIN Estado    E ON ML.Estado_ID    = E.Estado_ID
    WHERE (@Estado_ID IS NULL OR ML.Estado_ID = @Estado_ID)
    ORDER BY ML.FechaCreacion DESC;
END
GO


IF OBJECT_ID('[dbo].[sp_ObtenerMaterialPorID]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ObtenerMaterialPorID];
GO
CREATE PROCEDURE [dbo].[sp_ObtenerMaterialPorID]
    @Material_Catalogo_ID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ML.Material_Catalogo_ID,
        ML.Codigo,
        ML.Titulo,
        ML.Descripcion,
        ML.CantidadTotal,
        ML.CantidadDisponible,
        ML.FechaCreacion,
        ML.FechaActualizacion,
        A.Autor_ID,
        A.Nombre    AS NombreAutor,
        C.Categoria_ID,
        C.Categoria AS NombreCategoria,
        E.Estado_ID,
        E.Estado    AS NombreEstado
    FROM Material_Libro ML
        INNER JOIN Autor     A ON ML.Autor_ID     = A.Autor_ID
        INNER JOIN Categoria C ON ML.Categoria_ID = C.Categoria_ID
        INNER JOIN Estado    E ON ML.Estado_ID    = E.Estado_ID
    WHERE ML.Material_Catalogo_ID = @Material_Catalogo_ID;
END
GO


IF OBJECT_ID('[dbo].[sp_RegistrarMaterial]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_RegistrarMaterial];
GO
CREATE PROCEDURE [dbo].[sp_RegistrarMaterial]
    @Codigo             VARCHAR(20),
    @Titulo             VARCHAR(200),
    @Descripcion        VARCHAR(1000),
    @CantidadTotal      INT,
    @CantidadDisponible INT,
    @Categoria_ID       INT,
    @Estado_ID          INT,
    @Autor_ID           INT,
    @NombreAutor        VARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Material_Libro WHERE Codigo = @Codigo)
    BEGIN
        RAISERROR('Ya existe un material registrado con ese código.', 16, 1);
        RETURN;
    END

    IF @CantidadDisponible > @CantidadTotal
    BEGIN
        RAISERROR('La cantidad disponible no puede ser mayor a la cantidad total.', 16, 1);
        RETURN;
    END

    INSERT INTO Material_Libro
        (Codigo, Titulo, Descripcion, CantidadTotal, CantidadDisponible,
         FechaCreacion, FechaActualizacion, Categoria_ID, Estado_ID, Autor_ID)
    VALUES
        (@Codigo, @Titulo, @Descripcion, @CantidadTotal, @CantidadDisponible,
         GETDATE(), GETDATE(), @Categoria_ID, @Estado_ID, @Autor_ID);

    SELECT SCOPE_IDENTITY() AS Material_Catalogo_ID;
END
GO


IF OBJECT_ID('[dbo].[sp_EditarMaterial]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_EditarMaterial];
GO
CREATE PROCEDURE [dbo].[sp_EditarMaterial]
    @Material_Catalogo_ID INT,
    @Codigo               VARCHAR(20),
    @Titulo               VARCHAR(200),
    @Descripcion          VARCHAR(1000),
    @CantidadTotal        INT,
    @CantidadDisponible   INT,
    @Categoria_ID         INT,
    @Estado_ID            INT,
    @Autor_ID             INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Material_Libro WHERE Material_Catalogo_ID = @Material_Catalogo_ID)
    BEGIN
        RAISERROR('El material especificado no existe.', 16, 1);
        RETURN;
    END

    IF EXISTS (
        SELECT 1 FROM Material_Libro
        WHERE Codigo = @Codigo AND Material_Catalogo_ID <> @Material_Catalogo_ID
    )
    BEGIN
        RAISERROR('Ya existe otro material registrado con ese código.', 16, 1);
        RETURN;
    END

    IF @CantidadDisponible > @CantidadTotal
    BEGIN
        RAISERROR('La cantidad disponible no puede ser mayor a la cantidad total.', 16, 1);
        RETURN;
    END

    UPDATE Material_Libro
    SET Codigo             = @Codigo,
        Titulo             = @Titulo,
        Descripcion        = @Descripcion,
        CantidadTotal      = @CantidadTotal,
        CantidadDisponible = @CantidadDisponible,
        FechaActualizacion = GETDATE(),
        Categoria_ID       = @Categoria_ID,
        Estado_ID          = @Estado_ID,
        Autor_ID           = @Autor_ID
    WHERE Material_Catalogo_ID = @Material_Catalogo_ID;

    SELECT @@ROWCOUNT AS FilasAfectadas;
END
GO


IF OBJECT_ID('[dbo].[sp_CambiarEstadoMaterial]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_CambiarEstadoMaterial];
GO
CREATE PROCEDURE [dbo].[sp_CambiarEstadoMaterial]
    @Material_Catalogo_ID INT,
    @Estado_ID            INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Material_Libro WHERE Material_Catalogo_ID = @Material_Catalogo_ID)
    BEGIN
        RAISERROR('El material especificado no existe.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Estado WHERE Estado_ID = @Estado_ID)
    BEGIN
        RAISERROR('El estado especificado no es válido.', 16, 1);
        RETURN;
    END

    UPDATE Material_Libro
    SET Estado_ID          = @Estado_ID,
        FechaActualizacion = GETDATE()
    WHERE Material_Catalogo_ID = @Material_Catalogo_ID;

    SELECT @@ROWCOUNT AS FilasAfectadas;
END
GO


IF OBJECT_ID('[dbo].[sp_ObtenerCategorias]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ObtenerCategorias];
GO
CREATE PROCEDURE [dbo].[sp_ObtenerCategorias]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT C.Categoria_ID, C.Categoria, E.Estado AS NombreEstado
    FROM Categoria C
        INNER JOIN Estado E ON C.Estado_ID = E.Estado_ID
    WHERE E.Estado = 'Activo'
    ORDER BY C.Categoria ASC;
END
GO


IF OBJECT_ID('[dbo].[sp_ObtenerAutores]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ObtenerAutores];
GO
CREATE PROCEDURE [dbo].[sp_ObtenerAutores]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT A.Autor_ID, A.Nombre, E.Estado AS NombreEstado
    FROM Autor A
        INNER JOIN Estado E ON A.Estado_ID = E.Estado_ID
    WHERE E.Estado = 'Activo'
    ORDER BY A.Nombre ASC;
END
GO


IF OBJECT_ID('[dbo].[sp_ObtenerEstadosMaterial]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_ObtenerEstadosMaterial];
GO
CREATE PROCEDURE [dbo].[sp_ObtenerEstadosMaterial]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Estado_ID, Estado
    FROM Estado
    WHERE Estado IN ('Disponible', 'Prestado', 'Dañado', 'Perdido', 'Inactivo')
    ORDER BY Estado ASC;
END
GO


-- ============================================================
-- VERIFICACIÓN FINAL
-- Ejecutá esto al final para confirmar que todo quedó bien
-- ============================================================
SELECT 'Tablas' AS Tipo, name AS Nombre FROM sys.tables
UNION ALL
SELECT 'SP', name FROM sys.procedures
ORDER BY Tipo, Nombre;