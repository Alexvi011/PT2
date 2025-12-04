SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [dbo].[func_get_nombre_de_tipo_de_intervencion]
(
	@id TINYINT
)
RETURNS NVARCHAR(50)
AS BEGIN

	DECLARE @nombre NVARCHAR(50);

	SELECT
		@nombre = ti.[nombre] 
	FROM
		[dbo].[sisejucp_cnt_cat_tipo_intervencion] ti WITH(NOLOCK)
	WHERE
		ti.[id] = @id;

	RETURN ISNULL(@nombre, '');

END
