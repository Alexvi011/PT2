SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

INSERT INTO [dbo].[sisejucp_crp_cat_medio_solicitud](
	[nombre],
    [descripcion],
    [gbl_cat_estatus_id]
) VALUES 
	('No aplica', 'Sin selección o no aplica', 1),
	('Oficio', 'Medio de solicitud', 1),
	('Correo electrónico', 'Medio de solicitud', 1),
	('Otro', 'Medio de solicitud', 1);
GO