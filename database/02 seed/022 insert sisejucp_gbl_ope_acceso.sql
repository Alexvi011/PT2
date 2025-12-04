SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

INSERT INTO [dbo].[sisejucp_gbl_ope_acceso] (
	[gbl_adm_perfil_id],
	[gbl_adm_pantalla_id],
	[gbl_adm_funcion_id],
	[modificado_por],
	[modificado_el],
	[gbl_cat_estatus_id]
) VALUES 
	(1, 1, 1, 0, GETDATE(), 1),
	(1, 1, 2, 0, GETDATE(), 1),
	(1, 1, 3, 0, GETDATE(), 1),
	(1, 1, 4, 0, GETDATE(), 1),
	(1, 1, 5, 0, GETDATE(), 1),
	(1, 2, 1, 0, GETDATE(), 1),
	(1, 2, 2, 0, GETDATE(), 1),
	(1, 2, 3, 0, GETDATE(), 1),
	(1, 2, 4, 0, GETDATE(), 1),
	(1, 2, 5, 0, GETDATE(), 1),
	(1, 3, 1, 0, GETDATE(), 1),
	(1, 3, 2, 0, GETDATE(), 1),
	(1, 3, 3, 0, GETDATE(), 1),
	(1, 3, 4, 0, GETDATE(), 1),
	(1, 3, 5, 0, GETDATE(), 1),
	(1, 4, 1, 0, GETDATE(), 1),
	(1, 4, 2, 0, GETDATE(), 1),
	(1, 4, 3, 0, GETDATE(), 1),
	(1, 4, 4, 0, GETDATE(), 1),
	(1, 4, 5, 0, GETDATE(), 1),
	(1, 5, 1, 0, GETDATE(), 1),
	(1, 5, 2, 0, GETDATE(), 1),
	(1, 5, 3, 0, GETDATE(), 1),
	(1, 5, 4, 0, GETDATE(), 1),
	(1, 5, 5, 0, GETDATE(), 1);
GO
