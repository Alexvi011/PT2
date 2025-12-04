SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_get_home_menu]
(
	@perfil_id INT
)
AS BEGIN

	SELECT
		m.[modulo_id] AS 'ModuleId',
		m.[modulo_nombre] AS 'ModuleName',
		m.[modulo_ico] AS 'ModuleIco',
		m.[pantalla_id] AS 'ScreenId',
		m.[pantalla_nombre] AS 'ScreenName',
		m.[pantalla_ico] AS 'ScreenIco',
		m.[pantalla_path] AS 'ScreenPath'
	FROM 
		[dbo].[sisejucp_gbl_ope_acceso] a WITH(NOLOCK)
		INNER JOIN [dbo].[sisejucp_gbl_vw_menu] m ON (a.[gbl_adm_pantalla_id] = m.[pantalla_id] AND a.[gbl_adm_funcion_id] = m.[funcion_id])
	WHERE
		a.[gbl_adm_perfil_id] = @perfil_id
		AND a.[gbl_adm_funcion_id] = 1
		AND a.[gbl_cat_estatus_id] = 1;

END
