SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [dbo].[func_get_nombre_de_materia]
(
	@id TINYINT
)
RETURNS NVARCHAR(50)
AS BEGIN

	DECLARE @nombre NVARCHAR(50);

	SELECT
		@nombre = m.[nombre] 
	FROM
		[dbo].[sisejucp_cnt_cat_materia] m WITH(NOLOCK)
	WHERE
		m.[id] = @id;

	RETURN ISNULL(@nombre, '');

END
