SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [dbo].[func_get_nombre_de_persona_fiscal]
(
	@id INT
)
RETURNS NVARCHAR(50)
AS BEGIN

	DECLARE @nombre_completo NVARCHAR(262);

	SELECT
		@nombre_completo = pf.[nombre] + ' ' + pf.[apellido_paterno] + ' ' + pf.[apellido_materno]
	FROM
		[dbo].[sisejucp_cnt_adm_persona_fiscal] pf WITH(NOLOCK)
	WHERE
		pf.[id] = @id;

	RETURN LTRIM(RTRIM(ISNULL(@nombre_completo, '')));

END
