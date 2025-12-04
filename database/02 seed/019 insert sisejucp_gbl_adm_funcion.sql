SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

INSERT INTO [dbo].[sisejucp_gbl_adm_funcion] (
	[nombre],
	[descripcion],
	[modificado_por],
	[modificado_el],
	[gbl_cat_estatus_id]
) VALUES 
	('Consulta', 'Permite consultar la información básica.', 0, GETDATE(), 1),
	('Detalle', 'Permite visualizar la información detallada.', 0, GETDATE(), 1),
	('Crear', 'Permite crear un registo.', 0, GETDATE(), 1),
	('Editar', 'Permite actualizar un registro.', 0, GETDATE(), 1),
	('Eliminar', 'Permite eliminar un registro.', 0, GETDATE(), 1);
GO
