SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_login_sesion]
(
	@username NVARCHAR(100)
)
AS BEGIN

	SELECT
		u.[usuario_id] AS 'UserId',
		u.[persona_nombre] AS 'UserName',
		u.[perfil_id] AS 'ProfileId',
		u.[perfil_nombre] AS 'ProfileName'
	FROM 
		[dbo].[sisejucp_gbl_vw_sesion] u
	WHERE
		u.[username] = @username;

END
