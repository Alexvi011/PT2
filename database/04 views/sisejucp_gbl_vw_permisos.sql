SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [dbo].[sisejucp_gbl_vw_permisos] AS
	SELECT
		a.[gbl_adm_perfil_id] AS 'perfil_id',
		a.[gbl_adm_pantalla_id] AS 'pantalla_id',
		[dbo].[func_get_nombre_de_pantalla] (a.[gbl_adm_pantalla_id]) AS 'pantalla_nombre',
		a.[gbl_adm_funcion_id] AS 'funcion_id'
	FROM 
		[dbo].[sisejucp_gbl_ope_acceso] a WITH(NOLOCK)
	WHERE
		a.[gbl_cat_estatus_id] = 1;
