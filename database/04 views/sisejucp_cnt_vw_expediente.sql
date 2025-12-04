SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [dbo].[sisejucp_cnt_vw_expediente] AS
	SELECT
		e.[id] AS 'expediente_id',
		e.[alias] AS 'expediente_alias',
		e.[cnt_cat_clasificacion_id] AS 'clasificacion_id',
		[dbo].[func_get_nombre_de_clasificacion] (e.[cnt_cat_clasificacion_id]) AS 'clasificacion_nombre',
		e.[cnt_cat_materia_id] AS 'materia_id',
		[dbo].[func_get_nombre_de_materia] (e.[cnt_cat_materia_id]) AS 'materia_nombre',
		e.[cnt_cat_tipo_administracion_id] AS 'administracion_id',
        [dbo].[func_get_nombre_de_tipo_de_administracion] (e.[cnt_cat_tipo_administracion_id]) AS 'administracion_nombre',
		e.[cnt_cat_estatus_expediente_id] AS 'estado_id',
		[dbo].[func_get_nombre_de_estatus_expediente] (e.[cnt_cat_estatus_expediente_id]) AS 'estado_nombre',
		e.[gbl_cat_estatus_id] AS 'estatus_id',
		[dbo].[func_get_nombre_de_estatus] (e.[gbl_cat_estatus_id]) AS 'estatus_nombre',
		e.[modificado_el] AS 'expediente_fecha_modificacion'
	FROM 
		[dbo].[sisejucp_cnt_adm_expediente] e WITH(NOLOCK);
