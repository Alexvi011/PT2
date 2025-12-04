SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [dbo].[sisejucp_gbl_vw_menu] AS
	SELECT
		m.[id] AS 'modulo_id',
		m.[nombre] AS 'modulo_nombre',
		m.[ico] AS 'modulo_ico',
		p.[id] AS 'pantalla_id',
		p.[nombre] AS 'pantalla_nombre',
		p.[ico] AS 'pantalla_ico',
		p.[path] AS 'pantalla_path',
		f.[id] AS 'funcion_id',
		f.[nombre] AS 'funcion_nombre',
		pf.[gbl_cat_estatus_id] AS 'funcion_permitida'
	FROM
		[dbo].[sisejucp_gbl_rel_pantalla_funcion] pf WITH(NOLOCK)
		INNER JOIN [dbo].[sisejucp_gbl_adm_funcion] f WITH(NOLOCK) ON (pf.[gbl_adm_funcion_id] = f.[id])
		INNER JOIN [dbo].[sisejucp_gbl_adm_pantalla] p WITH(NOLOCK) ON (pf.[gbl_adm_pantalla_id] = p.[id])
		INNER JOIN [dbo].[sisejucp_gbl_adm_modulo] m WITH(NOLOCK) ON (p.[gbl_adm_modulo_id] = m.[id]);
