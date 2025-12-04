SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_val_perfil_nombre_en_uso]
(
	@perfil_id INT,
	@nombre NVARCHAR(50)
)
AS BEGIN

	SELECT CASE
		WHEN EXISTS (
			SELECT
				1
			FROM
				[dbo].[sisejucp_gbl_adm_perfil] p WITH(NOLOCK)
			WHERE
				p.[nombre] = @nombre
				AND p.[gbl_cat_estatus_id] != 3
				AND (
					(@perfil_id = 0) OR
					(@perfil_id > 0 AND p.[id] != @perfil_id)
				)
		) THEN 1
		ELSE  0 
	END

END
