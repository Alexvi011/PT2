SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

INSERT INTO [dbo].[sisejucp_gbl_adm_perfil] (
	[nombre],
	[descripcion],
	[modificado_por],
	[modificado_el],
	[gbl_cat_estatus_id]
) VALUES 
	('Administrador', 'Acceso a todas las pantallas y funciones del sistema', 0, GETDATE(), 1);
GO
