SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_val_perfil_en_uso]
(
	@perfil_id INT
)
AS BEGIN

	SELECT CASE
		WHEN EXISTS (
			SELECT
				1
			FROM
				[dbo].[sisejucp_gbl_adm_usuario] u WITH(NOLOCK)
			WHERE
				u.[gbl_adm_perfil_id] = @perfil_id
				AND u.[gbl_cat_estatus_id] != 3
		) THEN 1
		ELSE  0 
	END

END
