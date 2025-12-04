SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [dbo].[func_get_nombre_de_clasificacion]
(
	@id TINYINT
)
RETURNS NVARCHAR(50)
AS BEGIN

	DECLARE @nombre NVARCHAR(50);

	SELECT
		@nombre = c.[nombre] 
	FROM
		[dbo].[sisejucp_cnt_cat_clasificacion] c WITH(NOLOCK)
	WHERE
		c.[id] = @id;

	RETURN ISNULL(@nombre, '');

END
