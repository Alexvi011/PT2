SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [dbo].[sisejucp_gbl_vw_sesion] AS
	SELECT
		u.[id] AS 'usuario_id',
		[dbo].[func_get_nombre_de_persona] (u.[gbl_adm_persona_id]) AS 'persona_nombre',
		u.[gbl_adm_perfil_id] AS 'perfil_id',
		[dbo].[func_get_nombre_de_perfil] (u.[gbl_adm_perfil_id]) AS 'perfil_nombre',
		u.[username] AS 'username'
	FROM 
		[dbo].[sisejucp_gbl_adm_usuario] u WITH(NOLOCK)
	WHERE
		u.[gbl_cat_estatus_id] = 1
		AND u.[esta_bloqueado] = 0;
