SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [dbo].[func_get_nombre_de_tipo_de_contrato]
(
	@id TINYINT
)
RETURNS NVARCHAR(50)
AS BEGIN

	DECLARE @nombre NVARCHAR(50);

	SELECT
		@nombre = tc.[nombre] 
	FROM
		[dbo].[sisejucp_cnt_cat_tipo_contrato] tc WITH(NOLOCK)
	WHERE
		tc.[id] = @id;

	RETURN ISNULL(@nombre, '');

END
