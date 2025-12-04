SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

INSERT INTO [dbo].[sisejucp_gbl_adm_modulo] (
	[nombre],
	[descripcion],
	[ico],
	[modificado_por],
	[modificado_el],
	[gbl_cat_estatus_id]
) VALUES 
	('Configuración', 'Módulo para la administración de perfiles y usuarios.', 'bi-gear-wide-connected', 0, GETDATE(), 1),
	('Expedientes', 'Módulo para la administración legal de lo contencioso, corporativo y consultivo.', 'bi-folder-fill', 0, GETDATE(), 1);
GO
