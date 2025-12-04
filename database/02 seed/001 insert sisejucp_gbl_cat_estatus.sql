SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

INSERT INTO [dbo].[sisejucp_gbl_cat_estatus] (
	[nombre],
	[descripcion]
) VALUES 
	('Activo', 'Registros activos disponibles para su operación'),
    ('Inactivo', 'Registros con operación restringida'),
    ('Eliminado', 'Registros eliminados logicamente');
GO
