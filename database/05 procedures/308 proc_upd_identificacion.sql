SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_upd_identificacion]
(
    @expediente_id INT,
    @identificacion_id INT,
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
    
    UPDATE
        [dbo].[sisejucp_cnt_ope_identificacion]
    SET
        [cnt_cat_area_requirente_id] = @area_requirente_id,
        [numero] = @numero,
        [monto] = @monto,
        [monto_maximo] = @monto_maximo,
        [cnt_cat_riesgo_id] = @riesgo_id,
        [vigencia_inicial] = @vigencia_inicial,
        [vigencia_final] = @vigencia_final,
        [objeto] = @objeto,
        [tiene_convenio] = @tiene_convenio,
        [desc_convenio] = @desc_convenio,
        [autoridad] = @autoridad,
        [cnt_adm_persona_fiscal_id] = @persona_fiscal_id,
        [descripcion] = @descripcion,
        [cnt_cat_tipo_intervencion_id] = @tipo_intervencion_id,
        [cnt_cat_tipo_contrato_id] = @tipo_contrato_id,
        [cnt_cat_tipo_persona_id] = @tipo_persona_id,
        [nombre] = @nombre,
        [apellido_paterno] = @apellido_paterno,
        [apellido_materno] = @apellido_materno,
        [modificado_por] = @modificado_por,
        [modificado_el] = @modificado_el
    WHERE
        [cnt_adm_expediente_id] = @expediente_id
        AND [id] = @identificacion_id;

    DECLARE @ultimo_abogado_id INT;

    SELECT TOP 1
	    @ultimo_abogado_id = ria.[gbl_adm_persona_id]
	FROM
		[dbo].[sisejucp_cnt_rel_identificacion_abogado] ria WITH(NOLOCK)
	WHERE
		ria.[cnt_ope_identificacion_id] = @identificacion_id
    ORDER BY
        ria.[modificado_el] DESC;

    IF @ultimo_abogado_id IS NULL OR @ultimo_abogado_id != @abogado_id BEGIN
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
        )
    END

    SELECT @identificacion_id;
        
END
