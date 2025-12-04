SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [dbo].[fuc_get_nombre_de_medio_de_solicitud]
(
	@id TINYINT
)
RETURNS NVARCHAR(50)
AS BEGIN

	DECLARE @nombre NVARCHAR(50);

	SELECT
		@nombre = [nombre] 
	FROM
		[dbo].[sisejucp_crp_cat_medio_solicitud] WITH(NOLOCK)
	WHERE
		[id] = @id;

	RETURN ISNULL(@nombre, '');

END