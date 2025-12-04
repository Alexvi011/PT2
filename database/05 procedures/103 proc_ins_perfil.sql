SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_ins_perfil]
(
    @nombre NVARCHAR(50),
    @descripcion NVARCHAR(150),
    @json_form NVARCHAR(MAX),
    @modificado_por INT
) AS BEGIN
    
    DECLARE @modificado_el DATETIME = GETDATE();

    INSERT INTO [dbo].[sisejucp_gbl_adm_perfil] (
        [nombre],
        [descripcion],
        [modificado_por],
        [modificado_el],
        [gbl_cat_estatus_id]
    ) VALUES (
        @nombre,
        @descripcion,
        @modificado_por,
        @modificado_el,
        1
    );

    DECLARE @perfil_id INT = @@IDENTITY;

    INSERT INTO [dbo].[sisejucp_gbl_ope_acceso] (
        [gbl_adm_perfil_id],
        [gbl_adm_pantalla_id],
        [gbl_adm_funcion_id],
        [modificado_por],
        [modificado_el],
        [gbl_cat_estatus_id]
    ) SELECT
        @perfil_id,
        [ScreenId],
        [FunctionId],
        @modificado_por,
        @modificado_el,
        1
    FROM
        OPENJSON (@json_form) WITH (
            [ScreenId] TINYINT,
            [FunctionId] TINYINT
        );

    SELECT @perfil_id;
        
END
