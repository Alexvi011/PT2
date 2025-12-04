SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_ins_identificacion]
(
    @expediente_id INT,
    @tipo_persona_id TINYINT,
    @nombre NVARCHAR(100),
    @apellido_paterno NVARCHAR(80),
    @apellido_materno NVARCHAR(80),
    @area_requirente_id TINYINT,
    @numero NVARCHAR(50),
    @monto DECIMAL(17,2),
    @monto_maximo DECIMAL(17,2),
    @riesgo_id TINYINT,
    @vigencia_inicial DATETIME2(0),
    @vigencia_final DATETIME2(0),
    @objeto TEXT,
    @tiene_convenio BIT,
    @desc_convenio TEXT,
    @autoridad NVARCHAR(350),
    @descripcion TEXT,
    @tipo_contrato_id TINYINT,
    @tipo_intervencion_id TINYINT,
    @persona_fiscal_id INT,
    @abogado_id INT,
    @modificado_por INT
) AS BEGIN
    
    DECLARE @modificado_el DATETIME = GETDATE();
    
    INSERT INTO [dbo].[sisejucp_cnt_ope_identificacion] (
        [cnt_adm_expediente_id],
        [cnt_cat_area_requirente_id],
        [numero],
        [monto],
        [monto_maximo],
        [cnt_cat_riesgo_id],
        [vigencia_inicial],
        [vigencia_final],
        [objeto],
        [tiene_convenio],
        [desc_convenio],
        [autoridad],
        [cnt_adm_persona_fiscal_id],
        [descripcion],
        [cnt_cat_tipo_intervencion_id],
        [cnt_cat_tipo_contrato_id],
        [cnt_cat_tipo_persona_id],
        [nombre],
        [apellido_paterno],
        [apellido_materno],
        [modificado_por],
        [modificado_el],
        [gbl_cat_estatus_id]
    ) VALUES (
        @expediente_id,
        @area_requirente_id,
        @numero,
        @monto,
        @monto_maximo,
        @riesgo_id,
        @vigencia_inicial,
        @vigencia_final,
        @objeto,
        @tiene_convenio,
        @desc_convenio,
        @autoridad,
        @persona_fiscal_id,
        @descripcion,
        @tipo_intervencion_id,
        @tipo_contrato_id,
        @tipo_persona_id,
        @nombre,
        @apellido_paterno,
        @apellido_materno,
        @modificado_por,
        @modificado_el,
        1
    );

    DECLARE @identificacion_id INT = @@IDENTITY;
        
    INSERT INTO [dbo].[sisejucp_cnt_rel_identificacion_abogado] (
        [cnt_ope_identificacion_id],
        [gbl_adm_persona_id],
        [modificado_por],
        [modificado_el],
        [gbl_cat_estatus_id]
    )  VALUES (
        @identificacion_id,
        @abogado_id,
        @modificado_por,
        @modificado_el,
        1
    );

    SELECT @identificacion_id;
        
END
