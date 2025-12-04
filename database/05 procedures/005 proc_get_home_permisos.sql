SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_get_home_permisos]
(
	@perfil_id INT
)
AS BEGIN

	SELECT
		a.[pantalla_id] AS 'Id',
		a.[pantalla_nombre] AS 'Name',
		a.[funcion_id] AS 'Function'
	FROM 
		[dbo].[sisejucp_gbl_vw_permisos] a WITH(NOLOCK)
	WHERE
		a.[perfil_id] = @perfil_id;

END
