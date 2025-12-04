SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

INSERT INTO [dbo].[sisejucp_crp_cat_tipo_instrumento](
	[nombre],
    [descripcion],
    [gbl_cat_estatus_id]
) VALUES 
	('No aplica', 'Sin selección o no aplica', 1),
	('Contrato', 'Contrato', 1),
	('Convenio', 'Convenio', 1),
	('Acta', 'Acta', 1),
	('Otro', 'Otro', 1);
GO