SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [dbo].[func_get_nombre_de_persona]
(
	@id INT
)
RETURNS NVARCHAR(262)
AS BEGIN

	DECLARE @nombre_completo NVARCHAR(262);

	SELECT
		@nombre_completo = p.[nombre] + ' ' + p.[apellido_paterno] + ' ' + p.[apellido_materno]
	FROM
		[dbo].[sisejucp_gbl_adm_persona] p WITH(NOLOCK)
	WHERE
		p.[id] = @id;

	RETURN LTRIM(RTRIM(ISNULL(@nombre_completo, '')));

END
