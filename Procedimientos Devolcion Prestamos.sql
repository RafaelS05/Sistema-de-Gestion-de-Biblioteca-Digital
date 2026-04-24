IF OBJECT_ID('[dbo].[sp_RegistrarDevolucion]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[sp_RegistrarDevolucion];
GO
CREATE PROCEDURE [dbo].[sp_RegistrarDevolucion]
    @Material_Prestamo_ID INT,
    @EstadoResultante     VARCHAR(50)  -- 'Disponible', 'Dañado', 'Perdido'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- Validar que el préstamo exista y esté en estado Aprobado o Vencido
    DECLARE @EstadoActual VARCHAR(50),
            @MaterialID   INT;

    SELECT  @EstadoActual = E.Estado,
            @MaterialID   = MP.Material_Catalogo_ID
    FROM    Material_Prestamo MP
            INNER JOIN Estado E ON MP.Estado_ID = E.Estado_ID
    WHERE   MP.Material_Prestamo_ID = @Material_Prestamo_ID;

    IF @EstadoActual IS NULL
    BEGIN
        RAISERROR('El préstamo no existe.', 16, 1);
        RETURN;
    END

    IF @EstadoActual NOT IN ('Aprobado', 'Vencido')
    BEGIN
        RAISERROR('Solo se puede registrar devolución de préstamos Aprobados o Vencidos.', 16, 1);
        RETURN;
    END

    -- Validar que el estado resultante sea válido
    IF @EstadoResultante NOT IN ('Disponible', 'Dañado', 'Perdido')
    BEGIN
        RAISERROR('Estado resultante no válido.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;

    -- 1. Marcar el préstamo como Devuelto y registrar fecha
    DECLARE @EstadoDevuelto_ID INT;
    SELECT  @EstadoDevuelto_ID = Estado_ID FROM Estado WHERE Estado = 'Devuelto';

    UPDATE Material_Prestamo
    SET    FechaDevolucion = GETDATE(),
           Estado_ID       = @EstadoDevuelto_ID
    WHERE  Material_Prestamo_ID = @Material_Prestamo_ID;

    -- 2. Actualizar el estado del Material_Libro según el resultado
    DECLARE @NuevoEstadoMaterial_ID INT;
    SELECT  @NuevoEstadoMaterial_ID = Estado_ID FROM Estado WHERE Estado = @EstadoResultante;

    UPDATE Material_Libro
    SET    Estado_ID          = @NuevoEstadoMaterial_ID,
           FechaActualizacion = GETDATE()
    WHERE  Material_Catalogo_ID = @MaterialID;

    -- 3. Si el material quedó Disponible, incrementar CantidadDisponible
    IF @EstadoResultante = 'Disponible'
    BEGIN
        UPDATE Material_Libro
        SET    CantidadDisponible = CantidadDisponible + 1,
               FechaActualizacion = GETDATE()
        WHERE  Material_Catalogo_ID = @MaterialID;
    END

    COMMIT TRANSACTION;

    SELECT @@ROWCOUNT AS FilasAfectadas;
END
GO