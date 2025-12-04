SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_get_accesos_del_sistema]
(
    @perfil_id INT
) 
AS BEGIN

	IF @perfil_id  > 0 BEGIN 
		SELECT
			m.[modulo_nombre] AS 'ModuleName',
			m.[pantalla_id] AS 'ScreenId',
			m.[pantalla_nombre] AS 'ScreenName',
			m.[funcion_id] AS 'FunctionId',
			m.[funcion_nombre] AS 'FunctionName',
			m.[funcion_permitida] AS 'IsFunctionAllowed',
			(CASE (SELECT 
					a.[gbl_cat_estatus_id] 
				FROM
					[dbo].[sisejucp_gbl_ope_acceso] a WITH(NOLOCK) 
				WHERE 
					a.[gbl_adm_perfil_id] = @perfil_id 
					AND a.[gbl_adm_pantalla_id] = m.pantalla_id 
					AND a.[gbl_adm_funcion_id] = m.funcion_id) 
				WHEN 1 THEN 1 
				ELSE 0 END) AS 'IsFunctionEnabled'
		FROM 
			[dbo].[sisejucp_gbl_vw_menu] m;
	END
	ELSE BEGIN 
		SELECT
			m.[modulo_nombre] AS 'ModuleName',
			m.[pantalla_id] AS 'ScreenId',
			m.[pantalla_nombre] AS 'ScreenName',
			m.[funcion_id] AS 'FunctionId',
			m.[funcion_nombre] AS 'FunctionName',
			m.[funcion_permitida] AS 'IsFunctionAllowed',
			0 AS 'IsFunctionEnabled'
		FROM 
			[dbo].[sisejucp_gbl_vw_menu] m;
	END
        
END
