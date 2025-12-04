SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [dbo].[func_get_nombre_de_pantalla]
(
	@id TINYINT
)
RETURNS NVARCHAR(50)
AS BEGIN

	DECLARE @nombre NVARCHAR(50);

	SELECT
		@nombre = p.[nombre]
	FROM
		[dbo].[sisejucp_gbl_adm_pantalla] p WITH(NOLOCK)
	WHERE
		p.[id] = @id;

	RETURN LTRIM(RTRIM(ISNULL(@nombre, '')));

END
