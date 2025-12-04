SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_ins_informacion_general]
(
    @nombre_instrumento NVARCHAR(80),
    @fecha_firma DATETIME2(0),
    @vigencia_inicial DATETIME2(0),
    @vigencia_final DATETIME2(0),
    @finalizacion_anticipada BIT,
    @fecha_finalizacion DATETIME2(0),
    @tipo_instrumento_id TINYINT,
    @instrumento_id INT,
    @modificado_por INT
) AS BEGIN
    
    DECLARE @modificado_el DATETIME = GETDATE();
    
    INSERT INTO [dbo].[sisejucp_crp_adm_informacion_general](
        [nombre_instrumento],
        [fecha_firma],
        [vigencia_inicial],
        [vigencia_final],
        [finalizacion_anticipada],
        [fecha_finalizacion],
        [crp_cat_tipo_instrumento_id],
        [modificado_por],
        [modificado_el],
        [gbl_cat_estatus_id],
        [crp_adm_instrumento_juridico_id])
     VALUES(
        @nombre_instrumento,
        @fecha_firma,
        @vigencia_inicial,
        @vigencia_final,
        @finalizacion_anticipada,
        @fecha_finalizacion,
        @tipo_instrumento_id,
        @modificado_por,
        @modificado_el,
        1, --GBL_CAT_ESTATUS_ID
        @instrumento_id)

    DECLARE @informacionGeneral_id INT = @@IDENTITY;

    SELECT @informacionGeneral_id;       
END