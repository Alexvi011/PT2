SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [dbo].[func_get_nombre_de_unidad_administrativa]
(
	@id TINYINT
)
RETURNS NVARCHAR(50)
AS BEGIN

	DECLARE @nombre NVARCHAR(50);

	SELECT
		@nombre = u.[nombre] 
	FROM
		[dbo].[sisejucp_gbl_cat_unidad_administrativa] u WITH(NOLOCK)
	WHERE
		u.[id] = @id;

	RETURN ISNULL(@nombre, '');

END
