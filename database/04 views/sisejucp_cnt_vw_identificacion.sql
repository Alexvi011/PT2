SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [dbo].[sisejucp_cnt_vw_identificacion] AS
	SELECT
		i.[cnt_adm_expediente_id] AS 'expediente_id',
		i.[id] AS 'identificacion_id',
		i.[numero] AS 'numero',
		i.[monto] AS 'monto',
		i.[monto_maximo] AS 'monto_maximo',
		i.[vigencia_inicial] AS 'vigencia_inicial',
		i.[vigencia_final] AS 'vigencia_final',
		i.[objeto] AS 'objeto',
		i.[tiene_convenio] AS 'tiene_convenio',
		i.[desc_convenio] AS 'desc_convenio',
		i.[autoridad] AS 'autoridad',
		i.[descripcion] AS 'descripcion',
		i.[nombre] AS 'nombre',
		i.[apellido_paterno] AS 'apellido_paterno',
		i.[apellido_materno] AS 'apellido_materno',		
		i.[cnt_cat_area_requirente_id] AS 'area_requirente_id',
		[dbo].[func_get_nombre_de_area_requirente] (i.[cnt_cat_area_requirente_id]) AS 'area_requirente_nombre',
		i.[cnt_cat_riesgo_id] AS 'riesgo_id',
		[dbo].[func_get_nombre_de_riesgo] (i.[cnt_cat_riesgo_id]) AS 'riesgo_nombre',
		i.[cnt_cat_tipo_intervencion_id] AS 'tipo_intervencion_id',
		[dbo].[func_get_nombre_de_tipo_de_intervencion] (i.[cnt_cat_tipo_intervencion_id]) AS 'tipo_intervencion_nombre',
		i.[cnt_cat_tipo_contrato_id] AS 'tipo_contrato_id',
		[dbo].[func_get_nombre_de_tipo_de_contrato] (i.[cnt_cat_tipo_contrato_id]) AS 'tipo_contrato_nombre',
		i.[cnt_cat_tipo_persona_id] AS 'tipo_persona_id',
		[dbo].[func_get_nombre_de_tipo_de_persona] (i.[cnt_cat_tipo_persona_id]) AS 'tipo_persona_nombre',
		i.[cnt_adm_persona_fiscal_id] AS 'persona_fiscal_id',
		[dbo].[func_get_nombre_de_persona_fiscal] (i.[cnt_adm_persona_fiscal_id]) AS 'persona_fiscal_nombre',
		i.[gbl_cat_estatus_id] AS 'estatus_id',
		[dbo].[func_get_nombre_de_estatus] (i.[gbl_cat_estatus_id]) AS 'estatus_nombre',
		i.[modificado_el] AS 'expediente_fecha_modificacion'
	FROM 
		[dbo].[sisejucp_cnt_ope_identificacion] i WITH(NOLOCK);
