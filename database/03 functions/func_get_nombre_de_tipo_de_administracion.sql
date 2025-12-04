SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [dbo].[func_get_nombre_de_tipo_de_administracion]
(
	@id TINYINT
)
RETURNS NVARCHAR(50)
AS BEGIN

	DECLARE @nombre NVARCHAR(50);

	SELECT
		@nombre = a.[nombre] 
	FROM
		[dbo].[sisejucp_cnt_cat_tipo_administracion] a WITH(NOLOCK)
	WHERE
		a.[id] = @id;

	RETURN ISNULL(@nombre, '');

END
