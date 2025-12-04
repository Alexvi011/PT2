SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [dbo].[func_get_nombre_de_estatus_expediente]
(
	@id TINYINT
)
RETURNS NVARCHAR(50)
AS BEGIN

	DECLARE @nombre NVARCHAR(50);

	SELECT
		@nombre = e.[nombre] 
	FROM
		[dbo].[sisejucp_cnt_cat_estatus_expediente] e WITH(NOLOCK)
	WHERE
		e.[id] = @id;

	RETURN ISNULL(@nombre, '');

END
