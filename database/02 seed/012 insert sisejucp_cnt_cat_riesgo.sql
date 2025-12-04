SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

INSERT INTO [dbo].[sisejucp_cnt_cat_riesgo] (
	[nombre],
	[descripcion],
	[gbl_cat_estatus_id]
) VALUES 
    ('No aplica', 'Sin selección o no aplica', 1),
	('Alto', '', 1),
	('Medio', '', 1),
	('Bajo', '', 1);
GO
