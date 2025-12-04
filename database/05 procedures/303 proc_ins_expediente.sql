SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_ins_expediente]
(
    @alias NVARCHAR(100),
    @clasificacion_id TINYINT,
    @materia_id TINYINT,
    @administracion_id TINYINT,
    @modificado_por INT
) AS BEGIN
    
    DECLARE @modificado_el DATETIME = GETDATE();
    
    INSERT INTO [dbo].[sisejucp_cnt_adm_expediente] (
        [alias],
        [cnt_cat_clasificacion_id],
        [cnt_cat_materia_id],
        [cnt_cat_estatus_expediente_id],
        [cnt_cat_tipo_administracion_id],
        [modificado_por],
        [modificado_el],
        [gbl_cat_estatus_id]
    ) VALUES (
        @alias,
        @clasificacion_id,
        @materia_id,
        1,
        @administracion_id,
        @modificado_por,
        @modificado_el,
        1
    );

    DECLARE @expediente_id INT = @@IDENTITY;

    SELECT @expediente_id;
        
END
