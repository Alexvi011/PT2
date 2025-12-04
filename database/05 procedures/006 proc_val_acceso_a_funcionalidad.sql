SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[proc_val_acceso_a_funcionalidad]
(
	@perfil_id INT,
	@pantalla_id TINYINT,
	@funcion_id TINYINT
)
AS BEGIN

	IF EXISTS (
		SELECT
			a.[id]
		FROM
			[dbo].[sisejucp_gbl_ope_acceso] a WITH(NOLOCK)
		WHERE
			a.[gbl_adm_perfil_id] = @perfil_id
			AND a.[gbl_adm_pantalla_id] = @pantalla_id
			AND a.[gbl_adm_funcion_id] = @funcion_id
			AND a.[gbl_cat_estatus_id] = 1
	) SELECT 1;
	
	ELSE SELECT 0;

END
