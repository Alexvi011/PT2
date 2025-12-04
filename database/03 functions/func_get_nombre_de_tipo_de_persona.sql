SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [dbo].[func_get_nombre_de_tipo_de_persona]
(
	@id TINYINT
)
RETURNS NVARCHAR(50)
AS BEGIN

	DECLARE @nombre NVARCHAR(50);

	SELECT
		@nombre = tp.[nombre] 
	FROM
		[dbo].[sisejucp_cnt_cat_tipo_persona] tp WITH(NOLOCK)
	WHERE
		tp.[id] = @id;

	RETURN ISNULL(@nombre, '');

END
