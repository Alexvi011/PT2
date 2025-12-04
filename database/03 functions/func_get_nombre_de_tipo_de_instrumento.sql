SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [dbo].[func_get_nombre_de_tipo_de_instrumento]
(
	@id TINYINT
)
RETURNS NVARCHAR(50)
AS BEGIN

	DECLARE @nombre NVARCHAR(50);

	SELECT
		@nombre = [nombre] 
	FROM
		[dbo].[sisejucp_crp_cat_tipo_instrumento] WITH(NOLOCK)
	WHERE
		[id] = @id;

	RETURN ISNULL(@nombre, '');

END