SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [dbo].[sisejucp_gbl_vw_usuario] AS
	SELECT
		u.[id] AS 'usuario_id',
		p.[id] AS 'persona_id',
		p.[numero_empleado] AS 'persona_numero_empleado',
		[dbo].[func_get_nombre_de_persona] (u.[gbl_adm_persona_id]) AS 'persona_nombre_completo',
		p.[nombre] AS 'persona_nombre',
		p.[apellido_paterno] AS 'persona_apellido_paterno',
		p.[apellido_materno] AS 'persona_apellido_materno',
		p.[gbl_cat_unidad_administrativa_id] AS 'unidad_administrativa_id',
		[dbo].[func_get_nombre_de_unidad_administrativa] (p.[gbl_cat_unidad_administrativa_id]) AS 'unidad_administrativa_nombre',
		u.[gbl_adm_perfil_id] AS 'perfil_id',
		[dbo].[func_get_nombre_de_perfil] (u.[gbl_adm_perfil_id]) AS 'perfil_nombre',
		u.[username] AS 'username',
		u.[gbl_cat_estatus_id] AS 'estatus_id',
		[dbo].[func_get_nombre_de_estatus] (u.[gbl_cat_estatus_id]) AS 'estatus_nombre',
		u.[modificado_el] AS 'fecha_modificacion'
	FROM 
		[dbo].[sisejucp_gbl_adm_usuario] u WITH(NOLOCK)
		INNER JOIN [dbo].[sisejucp_gbl_adm_persona] p WITH(NOLOCK) ON (u.[gbl_adm_persona_id] = p.[id]);
