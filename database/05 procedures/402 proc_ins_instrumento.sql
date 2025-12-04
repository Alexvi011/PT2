SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_ins_instrumento]
(
    @nombre NVARCHAR(100),
    @apellido_paterno NVARCHAR(80),
    @apellido_materno NVARCHAR(80),
    @persona_moral BIT,
    @razon_social NVARCHAR(80),
    @fecha DATETIME2(0),
    @medio_solicitud_id TINYINT,
    @modificado_por INT
) AS BEGIN
    
    DECLARE @modificado_el DATETIME = GETDATE();
    
    INSERT INTO [dbo].[sisejucp_crp_adm_instrumento_juridico](
        [nombre],
        [apellido_paterno],
        [apellido_materno],
        [persona_moral],
        [razon_social],
        [fecha],
        [archivo_evidencia],
        [crp_cat_medio_solicitud_id],
        [modificado_por],
        [modificado_el],
        [gbl_cat_estatus_id]
     )VALUES(
        @nombre,
        @apellido_paterno,
        @apellido_materno,
        @persona_moral,
        @razon_social,
        @fecha,
        '', --ARCHIVO_EVIDENCIA
        @medio_solicitud_id,
        @modificado_por,
        @modificado_el,
        1 --GBL_CAT_ESTATUS_ID
     );

    DECLARE @instrumento_id INT = @@IDENTITY;

    SELECT @instrumento_id;       
END