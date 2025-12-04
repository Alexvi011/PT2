SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [dbo].[func_get_nombre_de_area_requirente]
(
	@id TINYINT
)
RETURNS NVARCHAR(50)
AS BEGIN

	DECLARE @nombre NVARCHAR(50);

	SELECT
		@nombre = ar.[nombre] 
	FROM
		[dbo].[sisejucp_cnt_cat_area_requirente] ar WITH(NOLOCK)
	WHERE
		ar.[id] = @id;

	RETURN ISNULL(@nombre, '');

END
